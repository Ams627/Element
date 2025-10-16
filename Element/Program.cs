using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

file class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0 || args.Contains("--help", StringComparer.OrdinalIgnoreCase))
        {
            PrintUsage();
            return;
        }

        bool full = args.Any(a => a.Equals("--full", StringComparison.OrdinalIgnoreCase) ||
                                  a.Equals("-f", StringComparison.OrdinalIgnoreCase));
        bool showGP = args.Any(a => a.Equals("--group-period", StringComparison.OrdinalIgnoreCase) ||
                                    a.Equals("-g", StringComparison.OrdinalIgnoreCase));

        // Non-flag terms are the queries
        var queries = args.Where(a => !a.StartsWith("-", StringComparison.Ordinal)).ToArray();
        if (queries.Length == 0)
        {
            Console.Error.WriteLine("No queries provided. See --help.");
            return;
        }

        var elements = ElementData.All;
        var byZ = elements.ToDictionary(e => e.Z);
        var bySym = elements.ToDictionary(e => e.Symbol.ToUpperInvariant());
        var byName = elements.ToDictionary(e => e.Name.ToUpperInvariant());

        foreach (var raw in queries)
        {
            if (!TryResolve(raw, byZ, bySym, byName, out var el))
            {
                Console.WriteLine($"?   {raw,-12}  (not found)");
                continue;
            }

            var cfg = ElectronConfig.ForAtomicNumber(el.Z);
            var pretty = full
                ? ElectronConfig.ToPretty(cfg, useNobleGasShorthand: false)
                : ElectronConfig.ToPretty(cfg, useNobleGasShorthand: true);

            string gpSuffix = "";
            if (showGP)
            {
                var gp = GroupPeriod.From(el.Z, cfg);
                gpSuffix = gp.HasGroup
                    ? $"  (Period {gp.Period}, Group {gp.Group})"
                    : $"  (Period {gp.Period}, Group —)";
            }

            Console.WriteLine($"{el.Z,3}  {el.Symbol,-3}  {el.Name,-13}  {pretty}{gpSuffix}");
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine("""
Usage:
  ec [--full|-f] [--group-period|-g] <Z|Symbol|Name> [<Z|Symbol|Name> ...]

Examples:
  ec 8 O Oxygen 24 Cr
  ec --full Cu 46 Palladium
  ec -g 16 S 29 Cu 46 Pd
Notes:
  • Numeric = atomic number Z
  • 1–2 letters = symbol
  • longer text = element name (case-insensitive)
  • Default prints noble-gas shorthand; use --full for full config
  • --group-period appends Period and Group (IUPAC 1–18; f-block shown as Group —)
""");
    }

    private static bool TryResolve(
        string input,
        IDictionary<int, Element> byZ,
        IDictionary<string, Element> bySym,
        IDictionary<string, Element> byName,
        out Element el)
    {
        el = default!;
        var s = input.Trim();

        // numeric => Z
        if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var z))
            return byZ.TryGetValue(z, out el);

        // symbol if length 1–2 and alphabetic
        if (s.Length is 1 or 2 && s.All(char.IsLetter))
        {
            var key = s.ToUpperInvariant();
            if (bySym.TryGetValue(key, out el)) return true;
        }

        // otherwise name (case-insensitive)
        var nameKey = s.ToUpperInvariant();
        return byName.TryGetValue(nameKey, out el);
    }
}

file readonly record struct Element(int Z, string Symbol, string Name);

file static class ElementData
{
    public static readonly Element[] All = new[]
    {
        new Element(1,"H","Hydrogen"), new Element(2,"He","Helium"),
        new Element(3,"Li","Lithium"), new Element(4,"Be","Beryllium"),
        new Element(5,"B","Boron"), new Element(6,"C","Carbon"),
        new Element(7,"N","Nitrogen"), new Element(8,"O","Oxygen"),
        new Element(9,"F","Fluorine"), new Element(10,"Ne","Neon"),
        new Element(11,"Na","Sodium"), new Element(12,"Mg","Magnesium"),
        new Element(13,"Al","Aluminium"), new Element(14,"Si","Silicon"),
        new Element(15,"P","Phosphorus"), new Element(16,"S","Sulfur"),
        new Element(17,"Cl","Chlorine"), new Element(18,"Ar","Argon"),
        new Element(19,"K","Potassium"), new Element(20,"Ca","Calcium"),
        new Element(21,"Sc","Scandium"), new Element(22,"Ti","Titanium"),
        new Element(23,"V","Vanadium"), new Element(24,"Cr","Chromium"),
        new Element(25,"Mn","Manganese"), new Element(26,"Fe","Iron"),
        new Element(27,"Co","Cobalt"), new Element(28,"Ni","Nickel"),
        new Element(29,"Cu","Copper"), new Element(30,"Zn","Zinc"),
        new Element(31,"Ga","Gallium"), new Element(32,"Ge","Germanium"),
        new Element(33,"As","Arsenic"), new Element(34,"Se","Selenium"),
        new Element(35,"Br","Bromine"), new Element(36,"Kr","Krypton"),
        new Element(37,"Rb","Rubidium"), new Element(38,"Sr","Strontium"),
        new Element(39,"Y","Yttrium"), new Element(40,"Zr","Zirconium"),
        new Element(41,"Nb","Niobium"), new Element(42,"Mo","Molybdenum"),
        new Element(43,"Tc","Technetium"), new Element(44,"Ru","Ruthenium"),
        new Element(45,"Rh","Rhodium"), new Element(46,"Pd","Palladium"),
        new Element(47,"Ag","Silver"), new Element(48,"Cd","Cadmium"),
        new Element(49,"In","Indium"), new Element(50,"Sn","Tin"),
        new Element(51,"Sb","Antimony"), new Element(52,"Te","Tellurium"),
        new Element(53,"I","Iodine"), new Element(54,"Xe","Xenon"),
        new Element(55,"Cs","Caesium"), new Element(56,"Ba","Barium"),
        new Element(57,"La","Lanthanum"), new Element(58,"Ce","Cerium"),
        new Element(59,"Pr","Praseodymium"), new Element(60,"Nd","Neodymium"),
        new Element(61,"Pm","Promethium"), new Element(62,"Sm","Samarium"),
        new Element(63,"Eu","Europium"), new Element(64,"Gd","Gadolinium"),
        new Element(65,"Tb","Terbium"), new Element(66,"Dy","Dysprosium"),
        new Element(67,"Ho","Holmium"), new Element(68,"Er","Erbium"),
        new Element(69,"Tm","Thulium"), new Element(70,"Yb","Ytterbium"),
        new Element(71,"Lu","Lutetium"), new Element(72,"Hf","Hafnium"),
        new Element(73,"Ta","Tantalum"), new Element(74,"W","Tungsten"),
        new Element(75,"Re","Rhenium"), new Element(76,"Os","Osmium"),
        new Element(77,"Ir","Iridium"), new Element(78,"Pt","Platinum"),
        new Element(79,"Au","Gold"), new Element(80,"Hg","Mercury"),
        new Element(81,"Tl","Thallium"), new Element(82,"Pb","Lead"),
        new Element(83,"Bi","Bismuth"), new Element(84,"Po","Polonium"),
        new Element(85,"At","Astatine"), new Element(86,"Rn","Radon"),
        new Element(87,"Fr","Francium"), new Element(88,"Ra","Radium"),
        new Element(89,"Ac","Actinium"), new Element(90,"Th","Thorium"),
        new Element(91,"Pa","Protactinium"), new Element(92,"U","Uranium"),
        new Element(93,"Np","Neptunium"), new Element(94,"Pu","Plutonium"),
        new Element(95,"Am","Americium"), new Element(96,"Cm","Curium"),
        new Element(97,"Bk","Berkelium"), new Element(98,"Cf","Californium"),
        new Element(99,"Es","Einsteinium"), new Element(100,"Fm","Fermium"),
        new Element(101,"Md","Mendelevium"), new Element(102,"No","Nobelium"),
        new Element(103,"Lr","Lawrencium"), new Element(104,"Rf","Rutherfordium"),
        new Element(105,"Db","Dubnium"), new Element(106,"Sg","Seaborgium"),
        new Element(107,"Bh","Bohrium"), new Element(108,"Hs","Hassium"),
        new Element(109,"Mt","Meitnerium"), new Element(110,"Ds","Darmstadtium"),
        new Element(111,"Rg","Roentgenium"), new Element(112,"Cn","Copernicium"),
        new Element(113,"Nh","Nihonium"), new Element(114,"Fl","Flerovium"),
        new Element(115,"Mc","Moscovium"), new Element(116,"Lv","Livermorium"),
        new Element(117,"Ts","Tennessine"), new Element(118,"Og","Oganesson"),
    };
}

file static class ElectronConfig
{
    // Aufbau order up to Og
    private static readonly (int n, char l, int cap)[] Order = new (int, char, int)[]
    {
        (1,'s',2),
        (2,'s',2),(2,'p',6),
        (3,'s',2),(3,'p',6),
        (4,'s',2),(3,'d',10),(4,'p',6),
        (5,'s',2),(4,'d',10),(5,'p',6),
        (6,'s',2),(4,'f',14),(5,'d',10),(6,'p',6),
        (7,'s',2),(5,'f',14),(6,'d',10),(7,'p',6),
    };

    private static readonly Dictionary<int, string> NobleGasByZ = new()
    {
        {2,"He"}, {10,"Ne"}, {18,"Ar"}, {36,"Kr"}, {54,"Xe"}, {86,"Rn"}, {118,"Og"}
    };

    // Selected ground-state irregularities
    private static readonly Dictionary<int, List<(int n, char l, int e)>> Exceptions = new()
    {
        {24, new(){ (4,'s',1),(3,'d',5) }},     // Cr
        {29, new(){ (4,'s',1),(3,'d',10)}},     // Cu
        {41, new(){ (5,'s',1),(4,'d',4) }},     // Nb
        {42, new(){ (5,'s',1),(4,'d',5) }},     // Mo
        {44, new(){ (5,'s',1),(4,'d',7) }},     // Ru
        {45, new(){ (5,'s',1),(4,'d',8) }},     // Rh
        {46, new(){ (5,'s',0),(4,'d',10)}},     // Pd
        {47, new(){ (5,'s',1),(4,'d',10)}},     // Ag
        {57, new(){ (6,'s',2),(5,'d',1),(4,'f',0) }}, // La
        {58, new(){ (6,'s',2),(5,'d',1),(4,'f',1) }}, // Ce
        {64, new(){ (6,'s',2),(5,'d',1),(4,'f',7) }}, // Gd
        {71, new(){ (6,'s',2),(5,'d',1),(4,'f',14)}}, // Lu
        {78, new(){ (6,'s',1),(5,'d',9) }},     // Pt
        {79, new(){ (6,'s',1),(5,'d',10)}},     // Au
        {89, new(){ (7,'s',2),(6,'d',1),(5,'f',0)}},  // Ac
        {91, new(){ (7,'s',2),(6,'d',1),(5,'f',2)}},  // Pa
        {92, new(){ (7,'s',2),(6,'d',1),(5,'f',3)}},  // U
        {93, new(){ (7,'s',2),(6,'d',1),(5,'f',4)}},  // Np
        {96, new(){ (7,'s',2),(6,'d',1),(5,'f',7)}},  // Cm
        {103,new(){ (7,'s',2),(7,'p',1),(6,'d',0)}},  // Lr
    };

    public static List<(int n, char l, int e)> ForAtomicNumber(int Z)
    {
        if (Z < 1 || Z > 118)
            throw new ArgumentOutOfRangeException(nameof(Z), "Supported range is 1..118.");

        var remaining = Z;
        var fill = new List<(int n, char l, int e)>();

        foreach (var (n, l, cap) in Order)
        {
            if (remaining <= 0) break;
            var take = Math.Min(cap, remaining);
            fill.Add((n, l, take));
            remaining -= take;
        }

        if (Exceptions.TryGetValue(Z, out var overrides))
        {
            foreach (var (n, l, e) in overrides)
            {
                var idx = fill.FindIndex(x => x.n == n && x.l == l);
                if (idx >= 0) fill[idx] = (n, l, e);
                else fill.Add((n, l, e));
            }
        }

        return fill.Where(x => x.e > 0)
                   .OrderBy(x => IndexOf(x.n, x.l))
                   .ToList();
    }

    public static string ToPretty(List<(int n, char l, int e)> config, bool useNobleGasShorthand)
    {
        if (!useNobleGasShorthand) return JoinOrbitals(config);

        var totalElectrons = config.Sum(x => x.e);
        var coreZ = NobleGasByZ.Keys
                               .Where(k => k < totalElectrons)
                               .OrderByDescending(k => k)
                               .FirstOrDefault();

        if (coreZ == 0)
            return JoinOrbitals(config);

        var coreCfg = ForAtomicNumber(coreZ);
        var trimmed = TrimPrefix(config, coreCfg);

        if (NobleGasByZ.TryGetValue(coreZ, out var sym))
        {
            var rest = JoinOrbitals(trimmed);
            return $"[{sym}] {(rest.Length == 0 ? "" : rest)}".TrimEnd();
        }
        return JoinOrbitals(config);
    }

    private static List<(int n, char l, int e)> TrimPrefix(
        List<(int n, char l, int e)> full,
        List<(int n, char l, int e)> prefix)
    {
        for (int i = 0; i < prefix.Count && i < full.Count; i++)
        {
            if (full[i].n == prefix[i].n && full[i].l == prefix[i].l && full[i].e == prefix[i].e)
                continue;
            return full; // mismatch => no trimming
        }
        return full.Skip(Math.Min(prefix.Count, full.Count)).ToList();
    }

    private static string JoinOrbitals(IEnumerable<(int n, char l, int e)> cfg)
        => string.Join(" ", cfg.Select(OrbitalToString));

    private static string OrbitalToString((int n, char l, int e) o)
        => $"{o.n}{o.l}{ToSuperscript(o.e)}";

    private static int IndexOf(int n, char l)
    {
        for (int i = 0; i < Order.Length; i++)
            if (Order[i].n == n && Order[i].l == l) return i;
        return int.MaxValue;
    }

    private static readonly Dictionary<char, char> Superscripts = new()
    {
        ['0'] = '⁰',
        ['1'] = '¹',
        ['2'] = '²',
        ['3'] = '³',
        ['4'] = '⁴',
        ['5'] = '⁵',
        ['6'] = '⁶',
        ['7'] = '⁷',
        ['8'] = '⁸',
        ['9'] = '⁹'
    };

    private static string ToSuperscript(int n)
    {
        var s = n.ToString(CultureInfo.InvariantCulture);
        return string.Concat(s.Select(c => Superscripts.TryGetValue(c, out var sup) ? sup : c));
    }
}

file readonly record struct GroupPeriod(int Period, int? Group)
{
    public bool HasGroup => Group.HasValue;

    public static GroupPeriod From(int Z, List<(int n, char l, int e)> cfg)
    {
        // Period = highest principal quantum number with any electrons
        int period = cfg.Max(x => x.n);

        // Special-cases first:
        if (Z == 1) return new(period, 1);       // H in Group 1 (common convention)
        if (Z == 2) return new(period, 18);      // He in Group 18 (noble gas)

        // Identify valence shell n (highest n present for s/p), and (n-1)d, (n-2)f
        int nMax = period;
        int ns = cfg.Where(x => x.n == nMax && x.l == 's').Sum(x => x.e);
        int np = cfg.Where(x => x.n == nMax && x.l == 'p').Sum(x => x.e);
        int nd = cfg.Where(x => x.n == nMax - 1 && x.l == 'd').Sum(x => x.e);
        int nf = cfg.Where(x => x.n == nMax - 2 && x.l == 'f').Sum(x => x.e);

        // If f electrons are present, it's f-block (lanthanoids/actinoids) — usually shown without group numbers.
        // Conventionally, La/Ac and sometimes Lu/Lr are counted as Group 3.
        if (nf > 0)
        {
            // La (57) and Ac (89) are Group 3 in most tables.
            if (Z == 57 || Z == 89) return new(period, 3);
            // Many modern tables place Lu/Lr in Group 3 as well:
            if (Z == 71 || Z == 103) return new(period, 3);
            return new(period, null);
        }

        // d-block: groups 3–12, using (n-1)d^a ns^b => group = a + b
        if (nd > 0)
        {
            int group = nd + ns; // Pd case (5s0 4d10) gives 10; Cu (4s1 3d10) gives 11, etc.
            // Clamp to 3..12 just in case
            group = Math.Max(3, Math.Min(12, group));
            return new(period, group);
        }

        // p-block: groups 13–18. Typically ns^2 np^x => group = 12 + x
        if (np > 0)
        {
            int group = 12 + np; // p^1 => 13, ... p^6 => 18
            return new(period, group);
        }

        // s-block: groups 1–2 (except He handled earlier)
        if (ns == 1) return new(period, 1);
        if (ns == 2) return new(period, 2);

        // Fallback: unknown (shouldn't hit)
        return new(period, null);
    }
}
