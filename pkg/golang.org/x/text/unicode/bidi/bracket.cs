// Copyright 2015 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

using list = container.list_package;
using fmt = fmt_package;
using sort = sort_package;
using container;

partial class bidi_package {

partial struct bracketType /*num:byte*/;

internal static bracketType bpNone => /* iota */ 0;
internal static bracketType bpOpen => 1;
internal static bracketType bpClose => 2;

partial struct bracketPair {
    internal nint opener;
    internal nint closer;
}

internal static @string String⁔(/*this*/ ref bracketPair b) {
    return fmt.Sprintf("(%v, %v)"u8, b.opener, b.closer);
}

partial struct bracketPairs /*[]bracketPair*/;

internal static nint Len⁔(/*this*/ bracketPairs b) { return len(b); }
internal static void Swap⁔(/*this*/ bracketPairs b, nint i, nint j) { (b[i], b[j]) = (b[j], b[i]); }
internal static bool Less⁔(/*this*/ bracketPairs b, nint i, nint j) { return b[i].opener < b[j].opener; }

internal static void resolvePairedBrackets(ref isolatingRunSequence s) {
    var evalᴛ1 = list.New();
    var p = new bracketPairer(
        sos: s.sos,
        openers: evalᴛ1,
        codesIsolatedRun: s.types,
        indexes: s.indexes
    );
    Class dirEmbed = L;
    if ((level)(s.level & 1) != 0) {
        dirEmbed = R;
    }
    p.locateBrackets(s.p.pairTypes, s.p.pairValues);
    p.resolveBrackets(dirEmbed, s.p.initialTypes);
}

partial struct bracketPairer {
    internal Class sos;
    internal ж<list.List> openers;
    internal bracketPairs pairPositions;
    internal slice<Class> codesIsolatedRun;
    internal slice<nint> indexes;
}

internal static bool matchOpener⁔(/*this*/ ref bracketPairer p, slice<rune> pairValues, nint opener, nint closer) {
    return pairValues[p.indexes[opener]] == pairValues[p.indexes[closer]];
}

internal static UntypedInt maxPairingDepth => 63;

internal static void locateBrackets⁔(/*this*/ ref bracketPairer p, slice<bracketType> pairTypes, slice<rune> pairValues) {
    foreach (var (i, index) in range(p.indexes)) {
        if (pairTypes[index] == bpNone || p.codesIsolatedRun[i] != ON) {
            continue;
        }
        switch (pairTypes[index]) {
        case var ᴛ when ᴛ == bpOpen: {
            if (p.openers.Len() == maxPairingDepth) {
                p.openers.Init();
                return;
            }
            p.openers.PushFront(i);
            break;
        }
        case var ᴛ when ᴛ == bpClose: {
            nint count = 0;
            for (var elem = p.openers.Front(); elem != nil; elem = elem.Next()) {
                count++;
                nint opener = (~elem).Value._<nint>();
                if (p.matchOpener(pairValues, opener, i)) {
                    p.pairPositions = append(p.pairPositions, new bracketPair(opener, i));
                    for (; count > 0; count--) {
                        var evalᴛ1 = p.openers.Front();
                        p.openers.Remove(evalᴛ1);
                    }
                    break;
                }
            }
            sort.Sort(p.pairPositions);
            break;
        }}

    }
}

internal static Class getStrongTypeN0⁔(/*this*/ ref bracketPairer p, nint index) {
    switch (p.codesIsolatedRun[index]) {
    case var ᴛ when ᴛ == EN || ᴛ == AN || ᴛ == AL || ᴛ == R: {
        return R;
    }
    case var ᴛ when ᴛ == L: {
        return L;
    }
    default: {
        return ON;
    }}

}

internal static Class classifyPairContent⁔(/*this*/ ref bracketPairer p, bracketPair loc, Class dirEmbed) {
    Class dirOpposite = ON;
    for (nint i = loc.opener + 1; i < loc.closer; i++) {
        Class dir = p.getStrongTypeN0(i);
        if (dir == ON) {
            continue;
        }
        if (dir == dirEmbed) {
            return dir;
        }
        dirOpposite = dir;
    }
    return dirOpposite;
}

internal static Class classBeforePair⁔(/*this*/ ref bracketPairer p, bracketPair loc) {
    for (nint i = loc.opener - 1; i >= 0; i--) {
        Class dir = p.getStrongTypeN0(i); if (dir != ON) {
            return dir;
        }
    }
    return p.sos;
}

internal static void assignBracketType⁔(/*this*/ ref bracketPairer p, bracketPair loc, Class dirEmbed, slice<Class> initialTypes) {
    Class dirPair = p.classifyPairContent(loc, dirEmbed);

    if (dirPair == ON) {
        return;
    }

    if (dirPair != dirEmbed) {
        dirPair = p.classBeforePair(loc);
        if (dirPair == dirEmbed || dirPair == ON) {
            dirPair = dirEmbed;
        }
    }

    p.setBracketsToType(loc, dirPair, initialTypes);
}

internal static void setBracketsToType⁔(/*this*/ ref bracketPairer p, bracketPair loc, Class dirPair, slice<Class> initialTypes) {
    p.codesIsolatedRun[loc.opener] = dirPair;
    p.codesIsolatedRun[loc.closer] = dirPair;

    for (nint i = loc.opener + 1; i < loc.closer; i++) {
        nint index = p.indexes[i];
        if (initialTypes[index] != NSM) {
            break;
        }
        p.codesIsolatedRun[i] = dirPair;
    }

    for (nint i = loc.closer + 1; i < len(p.indexes); i++) {
        nint index = p.indexes[i];
        if (initialTypes[index] != NSM) {
            break;
        }
        p.codesIsolatedRun[i] = dirPair;
    }
}

internal static void resolveBrackets⁔(/*this*/ ref bracketPairer p, Class dirEmbed, slice<Class> initialTypes) {
    foreach (var (_, loc) in range<bracketPair>(p.pairPositions)) {
        p.assignBracketType(loc, dirEmbed, initialTypes);
    }
}

} // end bidi_package
