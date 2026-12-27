// Copyright 2015 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

using bytes = bytes_package;
using ꓸꓸꓸOption = variadic<bidi_package.Option>;

partial class bidi_package {

partial struct Direction /*num:nint*/;

public static Direction LeftToRight => /* iota */ 0;
public static Direction RightToLeft => 1;
public static Direction Mixed => 2;
public static Direction Neutral => 3;

public partial struct options {
    internal Direction defaultDirection;
}

public delegate void Option(ж<options> _);

public static Option DefaultDirection(Direction d) {
    return [GoFunc("DefaultDirection.func1")] (ж<options> opts) => {
        opts.defaultDirection = d;
    };
}

partial struct Paragraph {
    internal slice<byte> p;
    internal Ordering o;
    internal slice<Option> opts;
    internal slice<Class> types;
    internal slice<bracketType> pairTypes;
    internal slice<rune> pairValues;
    internal slice<rune> runes;
    internal options options;
}

internal static (nint n, error err) prepareInput⁔(/*this*/ ref Paragraph p) {
    p.runes = bytes.Runes(p.p);
    nint bytecount = 0;
    p.pairTypes = default;
    p.pairValues = default;
    p.types = default;

    foreach (var (_, r) in range(p.runes)) {
        var (props, i) = LookupRune(r);
        bytecount += i;
        Class cls = props.Class();
        if (cls == B) {
            return (bytecount, default);
        }
        p.types = append(p.types, cls);
        if (props.IsOpeningBracket()) {
            p.pairTypes = append(p.pairTypes, bpOpen);
            p.pairValues = append(p.pairValues, r);
        } else if (props.IsBracket()) {
            p.pairTypes = append(p.pairTypes, bpClose);
            p.pairValues = append(p.pairValues, r);
        } else {
            p.pairTypes = append(p.pairTypes, bpNone);
            p.pairValues = append(p.pairValues, (rune)0);
        }
    }
    return (bytecount, default);
}

internal static (nint n, error err) SetBytes⁔(/*this*/ ref Paragraph p, slice<byte> b, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    p.p = b;
    p.opts = opts;
    return p.prepareInput();
}

internal static (nint n, error err) SetString⁔(/*this*/ ref Paragraph p, @string s, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    p.p = slice<byte>(s);
    p.opts = opts;
    return p.prepareInput();
}

internal static bool IsLeftToRight⁔(/*this*/ ref Paragraph p) {
    return p.Direction() == LeftToRight;
}

internal static Direction Direction⁔(/*this*/ ref Paragraph p) {
    return p.o.Direction();
}

internal static Run RunAt⁔(/*this*/ ref Paragraph p, nint pos) {
    nint c = 0;
    nint runNumber = 0;
    foreach (var (i, r) in range(p.o.runes)) {
        c += len(r);
        if (pos < c) {
            runNumber = i;
        }
    }
    return p.o.Run(runNumber);
}

internal static Ordering calculateOrdering(slice<level> levels, slice<rune> runes) {
    Direction curDir = default;

    Direction prevDir = Neutral;
    nint prevI = 0;

    var o = new Ordering();
    foreach (var (i, lvl) in range(levels)) {
        if ((level)(lvl % 2) == 0) {
            curDir = LeftToRight;
        } else {
            curDir = RightToLeft;
        }
        if (curDir != prevDir) {
            if (i > 0) {
                o.runes = append(o.runes, runes.slice(prevI, i));
                o.directions = append(o.directions, prevDir);
                o.startpos = append(o.startpos, prevI);
            }
            prevI = i;
            prevDir = curDir;
        }
    }
    o.runes = append(o.runes, runes.slice(prevI));
    o.directions = append(o.directions, prevDir);
    o.startpos = append(o.startpos, prevI);
    return o;
}

internal static (Ordering, error) Order⁔(/*this*/ ж<Paragraph> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p.types) == 0) {
        return (new Ordering(), default);
    }

    foreach (var (_, fn) in range(p.opts)) {
        fn(Ꮡp.Ꮡoptions);
    }
    var lvl = (level)(-1);
    if (p.options.defaultDirection == RightToLeft) {
        lvl = 1;
    }
    var (para, err) = newParagraph(p.types, p.pairTypes, p.pairValues, lvl);
    if (err != nil) {
        return (new Ordering(), err);
    }

    var levels = para.getLevels(slice<nint>([len(p.types)]));

    p.o = calculateOrdering(levels, p.runes);
    return (p.o, default);
}

internal static (Ordering, error) Line⁔(/*this*/ ref Paragraph p, nint start, nint end) {
    var lineTypes = p.types.slice(start, end);
    var (para, err) = newParagraph(lineTypes, p.pairTypes.slice(start, end), p.pairValues.slice(start, end), (level)(-1));
    if (err != nil) {
        return (new Ordering(), err);
    }
    var levels = para.getLevels(slice<nint>([len(lineTypes)]));
    var o = calculateOrdering(levels, p.runes.slice(start, end));
    return (o, default);
}

partial struct Ordering {
    internal slice<slice<rune>> runes;
    internal slice<Direction> directions;
    internal slice<nint> startpos;
}

internal static Direction Direction⁔(/*this*/ ref Ordering o) {
    return o.directions[0];
}

internal static nint NumRuns⁔(/*this*/ ref Ordering o) {
    return len(o.runes);
}

internal static Run Run⁔(/*this*/ ref Ordering o, nint i) {
    var r = new Run(
        runes: o.runes[i],
        direction: o.directions[i],
        startpos: o.startpos[i]
    );
    return r;
}

partial struct Run {
    internal slice<rune> runes;
    internal Direction direction;
    internal nint startpos;
}

internal static @string String⁔(/*this*/ ref Run r) {
    return (@string)r.runes;
}

internal static slice<byte> Bytes⁔(/*this*/ ref Run r) {
    return slice<byte>(r.String());
}

internal static Direction Direction⁔(/*this*/ ref Run r) {
    return r.direction;
}

internal static (nint start, nint end) Pos⁔(/*this*/ ref Run r) {
    return (r.startpos, r.startpos + len(r.runes) - 1);
}

public static slice<byte> AppendReverse(slice<byte> @out, slice<byte> @in) {
    var ret = new slice<byte>(len(@in) + len(@out));
    copy(ret, @out);
    var inRunes = bytes.Runes(@in);

    foreach (var (i, r) in range(inRunes)) {
        var (prop, _) = LookupRune(r);
        if (prop.IsBracket()) {
            inRunes[i] = prop.reverseBracket(r);
        }
    }

    for ((nint i, nint j) = (0, len(inRunes) - 1); i < j; (i, j) = (i + 1, j - 1)) {
        (inRunes[i], inRunes[j]) = (inRunes[j], inRunes[i]);
    }
    copy(ret.slice(len(@out)), (@string)inRunes);

    return ret;
}

public static @string ReverseString(@string s) {
    var input = slice<rune>(s);
    nint li = len(input);
    var ret = new slice<rune>(li);
    foreach (var (i, r) in range(input)) {
        var (prop, _) = LookupRune(r);
        if (prop.IsBracket()) {
            ret[li - i - 1] = prop.reverseBracket(r);
        } else {
            ret[li - i - 1] = r;
        }
    }
    return (@string)ret;
}

} // end bidi_package
