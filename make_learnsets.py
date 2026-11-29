#!/usr/bin/env python3
"""
make_learnsets.py - builds Pkms/LearnsetData.cs (Gen 3 learnsets) from Pokemon Showdown's data files.

Run once from your project folder (the one that contains Test.csproj and Pkms/):

    python make_learnsets.py

It downloads 3 files from github.com/smogon/pokemon-showdown (cached in ./.showdown_cache):
    data/learnsets.ts   - the learnsets themselves
    data/pokedex.ts     - national dex numbers + evolution info (prevo)
    data/moves.ts       - move numbers
then writes Pkms/LearnsetData.cs.  Rebuild the project afterwards; pokemon.db is re-created
automatically.  Use --offline to reuse the cache (you can also just drop the three .ts files
into the cache folder by hand).

Rules (Gen 3 only):
  * Showdown tags every learn method with the generation it applies to ("3L25" = level 25 in gen 3,
    "3M" = TM/HM, "3T" = tutor, "3E" = egg move, "3S0" = event).  Only tags starting with 3 count,
    so Gen 1/2-only and Gen 4+ moves are ignored.
  * L, M, T and E count.  Event-only moves (S) do NOT count unless you pass --events.
  * evolved Pokemon also inherit everything their pre-evolutions can learn
    (Showdown lists egg moves and early level-up moves only on the base stage).
  * Pokemon are matched to your database by national dex number, moves by Showdown move number
    (your database ids are the official numbers), so spelling differences don't matter.
"""
import argparse, hashlib, os, re, sys, urllib.request

BASE = "https://raw.githubusercontent.com/smogon/pokemon-showdown/master/data/"
FILES = {"learnsets": "learnsets.ts", "pokedex": "pokedex.ts", "moves": "moves.ts"}
GEN = "3"


def norm(s: str) -> str:
    return re.sub(r"[^a-z0-9]", "", s.lower().replace("♀", "f").replace("♂", "m"))


def fetch(key, cache, offline):
    path = os.path.join(cache, FILES[key])
    if not os.path.exists(path):
        if offline:
            sys.exit(f"--offline given but {path} is missing")
        os.makedirs(cache, exist_ok=True)
        print(f"downloading {FILES[key]} ...", flush=True)
        req = urllib.request.Request(BASE + FILES[key], headers={"User-Agent": "make_learnsets.py"})
        with urllib.request.urlopen(req) as r, open(path, "wb") as f:
            f.write(r.read())
    with open(path, encoding="utf-8") as f:
        return f.read().replace("\r\n", "\n")


def parse_pkdatabase(cs_path):
    """Pull (id, name) rows out of the INSERT statements in PkDatabase.cs."""
    text = open(cs_path, encoding="utf-8-sig").read()
    row = re.compile(r"^\s*\((\d+),\s*'((?:[^']|'')*)'", re.M)

    def section(start_marker, end_marker=None):
        i = text.index(start_marker)
        j = text.index(end_marker, i) if end_marker else len(text)
        return {int(m.group(1)): m.group(2).replace("''", "'") for m in row.finditer(text[i:j])}

    pokemon = section("INSERT INTO Pokemon VALUES", "INSERT INTO Moves VALUES")
    moves = section("INSERT INTO Moves VALUES")
    return pokemon, moves


ENTRY = re.compile(r"^\t([a-z0-9_]+): \{\s*$")
FIELD = re.compile(r'^\t\t(num|name|prevo|baseSpecies): (?:"((?:[^"\\]|\\.)*)"|(-?\d+)),?\s*$')


def parse_simple(text):
    """pokedex.ts / moves.ts -> {key: {num, name, prevo, baseSpecies}} (top-level entries only)."""
    out, cur = {}, None
    for line in text.split("\n"):
        m = ENTRY.match(line)
        if m:
            cur = out.setdefault(m.group(1), {})
            continue
        if cur is None:
            continue
        f = FIELD.match(line)
        if f:
            cur[f.group(1)] = int(f.group(3)) if f.group(3) is not None else f.group(2)
    return out


MOVE_LINE = re.compile(r'^\t\t\t([a-z0-9_]+): \[(.*)\],?\s*$')
SOURCE = re.compile(r'"(\d+)([A-Za-z])(\d*)"')


def parse_learnsets(text, letters):
    """learnsets.ts -> {species key: set(move keys)} containing only generation-GEN sources."""
    out, cur, in_ls = {}, None, False
    for line in text.split("\n"):
        m = ENTRY.match(line)
        if m:
            cur, in_ls = m.group(1), False
            out.setdefault(cur, set())
            continue
        if cur is None:
            continue
        if line.startswith("\t\tlearnset: {"):
            in_ls = True
            continue
        if in_ls:
            if re.match(r"^\t\t\},?\s*$", line):
                in_ls = False
                continue
            mv = MOVE_LINE.match(line)
            if mv and any(g == GEN and k in letters for g, k, _ in SOURCE.findall(mv.group(2))):
                out[cur].add(mv.group(1))
    return out


def explain(poke_name, move_name, db_pokemon, db_moves, chain_of, learn_raw, move_num, letters, full):
    pid = next((i for i, n in db_pokemon.items() if norm(n) == norm(poke_name)), None)
    mid = next((i for i, n in db_moves.items() if norm(n) == norm(move_name)), None)
    if pid is None:
        sys.exit(f"no Pokemon called '{poke_name}' in PkDatabase.cs")
    if mid is None:
        sys.exit(f"no move called '{move_name}' in PkDatabase.cs")
    chain = chain_of(pid)
    keys = [k for k, n in move_num.items() if n == mid]
    print(f"{db_pokemon[pid]} (#{pid}) / {db_moves[mid]} (id {mid}, Showdown move key(s) {keys})")
    print(f"evolution chain used for inheritance: {' <- '.join(chain)}")
    print(f"result: {'LEARNABLE' if mid in full[pid] else 'not learnable'}")
    found = False
    for sp in chain:
        for k in keys:
            srcs = learn_raw.get(sp, {}).get(k)
            if srcs:
                found = True
                shown = []
                for s in srcs:
                    g, kind = re.match(r"(\d+)([A-Za-z])", s).groups()
                    shown.append(f"{s}{' (COUNTED)' if g == GEN and kind in letters else ' (ignored)'}")
                print(f"  {sp}.{k}: {', '.join(shown)}")
    if not found:
        print("  no entry for it in learnsets.ts for this evolution line")


def parse_learnsets_raw(text):
    """Like parse_learnsets but keeps every source code (only used by --why)."""
    out, cur, in_ls = {}, None, False
    for line in text.split("\n"):
        m = ENTRY.match(line)
        if m:
            cur, in_ls = m.group(1), False
            out.setdefault(cur, {})
            continue
        if cur is None:
            continue
        if line.startswith("\t\tlearnset: {"):
            in_ls = True
            continue
        if in_ls:
            if re.match(r"^\t\t\},?\s*$", line):
                in_ls = False
                continue
            mv = MOVE_LINE.match(line)
            if mv:
                out[cur][mv.group(1)] = re.findall(r'"([^"]+)"', mv.group(2))
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--project", default=".", help="folder containing Pkms/PkDatabase.cs (default: .)")
    ap.add_argument("--cache", default=None, help="download cache folder (default: <project>/.showdown_cache)")
    ap.add_argument("--offline", action="store_true", help="don't download; use the cache")
    ap.add_argument("--events", action="store_true", help="also count event-only moves (Showdown 'S' sources)")
    ap.add_argument("--why", nargs=2, metavar=("POKEMON", "MOVE"),
                    help='explain one result and exit, e.g. --why Snorlax "Zap Cannon" (writes nothing)')
    args = ap.parse_args()

    project = args.project
    cache = args.cache or os.path.join(project, ".showdown_cache")
    cs_path = os.path.join(project, "Pkms", "PkDatabase.cs")
    if not os.path.exists(cs_path):
        sys.exit(f"can't find {cs_path} - run this from the project folder or pass --project")

    db_pokemon, db_moves = parse_pkdatabase(cs_path)
    if not db_pokemon or not db_moves:
        sys.exit("couldn't read the Pokemon/Moves rows from PkDatabase.cs")
    print(f"PkDatabase.cs: {len(db_pokemon)} Pokemon, {len(db_moves)} moves")

    texts = {k: fetch(k, cache, args.offline) for k in FILES}
    letters = set("LMTE") | ({"S"} if args.events else set())

    dex = parse_simple(texts["pokedex"])
    moves = parse_simple(texts["moves"])
    own = parse_learnsets(texts["learnsets"], letters)
    if len(own) < 300 or len(dex) < 300 or len(moves) < 300:
        sys.exit(f"parsed too little (learnsets {len(own)}, pokedex {len(dex)}, moves {len(moves)}) - "
                 "the Showdown file format may have changed")
    print(f"Showdown: {len(own)} learnsets, {len(dex)} species, {len(moves)} moves")

    # species key -> DB id (base species only), and prevo links
    key_of_id = {}
    for k, d in dex.items():
        n = d.get("num")
        if isinstance(n, int) and n in db_pokemon and "baseSpecies" not in d:
            key_of_id.setdefault(n, k)
    id_of_name = {norm(d["name"]): k for k, d in dex.items() if "name" in d}
    missing = [db_pokemon[i] for i in db_pokemon if i not in key_of_id]
    if missing:
        print(f"  warning: {len(missing)} of your Pokemon have no Showdown species: {', '.join(missing[:10])}...")
    for i, k in key_of_id.items():
        if norm(dex[k].get("name", "")) != norm(db_pokemon[i]):
            print(f"  note: #{i} is '{db_pokemon[i]}' in your database but '{dex[k].get('name')}' in Showdown (matched by number)")

    def chain_of(pid):
        chain, cur = [], key_of_id.get(pid)
        while cur and cur not in chain:
            chain.append(cur)
            prevo = dex.get(cur, {}).get("prevo")
            cur = id_of_name.get(norm(prevo)) if prevo else None
        return chain

    # move key -> DB move id (Showdown move number == official id == your id)
    move_num = {}
    for k, d in moves.items():
        n = d.get("num")
        if isinstance(n, int) and n in db_moves:
            move_num[k] = n
            if norm(d.get("name", "")) != norm(db_moves[n]):
                print(f"  note: move #{n} is '{db_moves[n]}' in your database but '{d.get('name')}' in Showdown (matched by number)")

    unknown = sorted({m for s in own.values() for m in s if m not in move_num})
    if unknown:
        print("  gen 3 moves in Showdown with no match in your database:", ", ".join(unknown))

    full = {}
    for pid in db_pokemon:
        got = set()
        for sp in chain_of(pid):
            got |= {move_num[m] for m in own.get(sp, ()) if m in move_num}
        full[pid] = got

    if args.why:
        raw = parse_learnsets_raw(texts["learnsets"])
        explain(args.why[0], args.why[1], db_pokemon, db_moves, chain_of, raw, move_num, letters, full)
        return

    empty = [db_pokemon[p] for p, m in full.items() if not m]
    if empty:
        print(f"  warning: {len(empty)} Pokemon ended up with no moves: {', '.join(empty[:10])}...")

    lines = [f"{pid}:{','.join(str(m) for m in sorted(moves_))}" for pid, moves_ in sorted(full.items()) if moves_]
    version = int(hashlib.sha1("\n".join(lines).encode()).hexdigest()[:6], 16) % 1_000_000 + 1
    out = os.path.join(project, "Pkms", "LearnsetData.cs")
    body = ",\n".join(f'            "{l}"' for l in lines)
    with open(out, "w", encoding="utf-8-sig", newline="") as f:
        f.write(f"""namespace Test.Pkms
{{
    // Generated by make_learnsets.py (source: Pokemon Showdown) - do not edit by hand.
    public static class LearnsetData
    {{
        // Changes whenever the data changes, which makes PkDatabase rebuild pokemon.db automatically.
        public const int Version = {version};

        // One line per Pokemon: "<pokemonId>:<moveId>,<moveId>,..."
        public static readonly string[] Lines =
        {{
{body}
        }};
    }}
}}
""".replace("\n", "\r\n"))
    total = sum(len(m) for m in full.values())
    print(f"wrote {out}: {len(lines)} Pokemon, {total} learnable moves in total")


if __name__ == "__main__":
    main()
