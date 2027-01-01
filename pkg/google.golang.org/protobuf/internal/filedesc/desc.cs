// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using bytes = bytes_package;
using fmt = fmt_package;
using strings = strings_package;
using sync = sync_package;
using atomic = global::go.sync.atomic_package;
using descfmt = global::go.google.golang.org.protobuf.@internal.descfmt_package;
using descopts = global::go.google.golang.org.protobuf.@internal.descopts_package;
using defval = global::go.google.golang.org.protobuf.@internal.encoding.defval_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.sync;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class filedesc_package {

partial struct Edition /*num:int32*/;

public static Edition EditionUnknown => 0;
public static Edition EditionProto2 => 998;
public static Edition EditionProto3 => 999;
public static Edition Edition2023 => 1000;
public static Edition Edition2024 => 1001;
public static Edition EditionUnstable => 9999;
public static Edition EditionUnsupported => 100000;

partial struct File {
    /*embed*/ internal fileRaw fileRaw;
    public FileL1 L1;
    internal uint32 once;
    internal sync.Mutex mu;
    public ж<FileL2> L2;
}

partial struct FileL1 {
    public protoreflect.Syntax Syntax;
    public Edition Edition;
    public @string Path;
    public protoreflect.FullName Package;
    public Enums Enums;
    public Messages Messages;
    public Extensions Extensions;
    public Services Services;
    public EditionFeatures EditionFeatures;
}

partial struct FileL2 {
    public Func<protoreflect.ProtoMessage> Options;
    public FileImports Imports;
    public Func<protoreflect.FileImports> OptionImports;
    public SourceLocations Locations;
}

partial struct EditionFeatures {
    public nint StripEnumPrefix;
    public bool IsFieldPresence;
    public bool IsLegacyRequired;
    public bool IsOpenEnum;
    public bool IsPacked;
    public bool IsUTF8Validated;
    public bool IsDelimitedEncoded;
    public bool IsJSONCompliant;
    public bool GenerateLegacyUnmarshalJSON;
    public nint APILevel;
}

internal static protoreflect.FileDescriptor ParentFile⁔(/*this*/ ж<File> Ꮡfd) { return new FileжFileDescriptor(Ꮡfd); }
internal static protoreflect.Descriptor Parent⁔(/*this*/ ref File fd) { return default; }
internal static nint Index⁔(/*this*/ ref File fd) { return 0; }
internal static protoreflect.Syntax Syntax⁔(/*this*/ ref File fd) { return fd.L1.Syntax; }
internal static protoreflect.Name Name⁔(/*this*/ ref File fd) { return fd.L1.Package.Name(); }
internal static protoreflect.FullName FullName⁔(/*this*/ ref File fd) { return fd.L1.Package; }
internal static bool IsPlaceholder⁔(/*this*/ ref File fd) { return false; }
internal static partial protoreflect.ProtoMessage Options⁔(/*this*/ ж<File> Ꮡfd) {
    var f = Ꮡfd.lazyInit().Options; if (f != nil) {
        return f();
    }
    return descopts.File;
}
internal static @string Path⁔(/*this*/ ref File fd) { return fd.L1.Path; }
internal static protoreflect.FullName Package⁔(/*this*/ ref File fd) { return fd.L1.Package; }
internal static protoreflect.FileImports Imports⁔(/*this*/ ж<File> Ꮡfd) { return new FileImportsжFileImports(Ꮡfd.lazyInit().ᏑImports); }
internal static protoreflect.EnumDescriptors Enums⁔(/*this*/ ж<File> Ꮡfd) { return new EnumsжEnumDescriptors(Ꮡfd.ᏑL1.ᏑEnums); }
internal static protoreflect.MessageDescriptors Messages⁔(/*this*/ ж<File> Ꮡfd) { return new MessagesжMessageDescriptors(Ꮡfd.ᏑL1.ᏑMessages); }
internal static protoreflect.ExtensionDescriptors Extensions⁔(/*this*/ ж<File> Ꮡfd) { return new ExtensionsжExtensionDescriptors(Ꮡfd.ᏑL1.ᏑExtensions); }
internal static protoreflect.ServiceDescriptors Services⁔(/*this*/ ж<File> Ꮡfd) { return new ServicesжServiceDescriptors(Ꮡfd.ᏑL1.ᏑServices); }
internal static protoreflect.SourceLocations SourceLocations⁔(/*this*/ ж<File> Ꮡfd) { return new SourceLocationsжSourceLocations(Ꮡfd.lazyInit().ᏑLocations); }
internal static partial void Format⁔(/*this*/ ж<File> Ꮡfd, fmt.State s, rune r) { descfmt.FormatDesc(s, r, new FileжDescriptor(Ꮡfd)); }
internal static void ProtoType⁔(/*this*/ ref File fd, protoreflect.FileDescriptor _) { }
internal static void ProtoInternal⁔(/*this*/ ref File fd, pragma.DoNotImplement _) { }

internal static int32 Edition⁔(/*this*/ ref File fd) { return (int32)fd.L1.Edition; }
internal static partial protoreflect.FileImports OptionImports⁔(/*this*/ ж<File> Ꮡfd) {
    var f = Ꮡfd.lazyInit().OptionImports; if (f != nil) {
        return f();
    }
    return new FileImportsжFileImports(emptyFiles);
}

internal static ж<FileL2> lazyInit⁔(/*this*/ ж<File> Ꮡfd) {
    ref var fd = ref Ꮡfd.DerefOrNull();

    if (atomic.LoadUint32(Ꮡfd.Ꮡonce) == 0) {
        Ꮡfd.lazyInitOnce();
    }
    return fd.L2;
}

internal static void lazyInitOnce⁔(/*this*/ ж<File> Ꮡfd) {
    ref var fd = ref Ꮡfd.DerefOrNull();

    fd.mu.Lock();
    if (fd.L2 == nil) {
        Ꮡfd.lazyRawInit();
    }
    atomic.StoreUint32(Ꮡfd.Ꮡonce, 1);
    fd.mu.Unlock();
}

internal static @string GoPackagePath⁔(/*this*/ ref File fd) {
    return fd.builder.GoPackagePath;
}

partial struct Enum {
    /*embed*/ public Base Base;
    public EnumL1 L1;
    public ж<EnumL2> L2;
}

partial struct EnumL1 {
    public EditionFeatures EditionFeatures;
    public int32 Visibility;
    internal bool eagerValues;
}

partial struct EnumL2 {
    public Func<protoreflect.ProtoMessage> Options;
    public EnumValues Values;
    public Names ReservedNames;
    public EnumRanges ReservedRanges;
}

partial struct EnumValue {
    /*embed*/ public Base Base;
    public EnumValueL1 L1;
}

partial struct EnumValueL1 {
    public Func<protoreflect.ProtoMessage> Options;
    public protoreflect.EnumNumber Number;
}

internal static partial protoreflect.ProtoMessage Options⁔(/*this*/ ref Enum ed) {
    var f = ed.lazyInit().Options; if (f != nil) {
        return f();
    }
    return descopts.Enum;
}
internal static protoreflect.EnumValueDescriptors Values⁔(/*this*/ ref Enum ed) {
    if (ed.L1.eagerValues) {
        return new EnumValuesжEnumValueDescriptors(ed.L2.ᏑValues);
    }
    return new EnumValuesжEnumValueDescriptors(ed.lazyInit().ᏑValues);
}
internal static protoreflect.Names ReservedNames⁔(/*this*/ ref Enum ed) { return new NamesжNames(ed.lazyInit().ᏑReservedNames); }
internal static protoreflect.EnumRanges ReservedRanges⁔(/*this*/ ref Enum ed) { return new EnumRangesжEnumRanges(ed.lazyInit().ᏑReservedRanges); }
internal static partial void Format⁔(/*this*/ ж<Enum> Ꮡed, fmt.State s, rune r) { descfmt.FormatDesc(s, r, new EnumжDescriptor(Ꮡed)); }
internal static void ProtoType⁔(/*this*/ ref Enum ed, protoreflect.EnumDescriptor _) { }

internal static int32 Visibility⁔(/*this*/ ref Enum ed) { return ed.L1.Visibility; }

internal static ж<EnumL2> lazyInit⁔(/*this*/ ref Enum ed) {
    ed.L0.ParentFile.lazyInit();
    return ed.L2;
}
internal static bool IsClosed⁔(/*this*/ ref Enum ed) {
    return !ed.L1.EditionFeatures.IsOpenEnum;
}

internal static partial protoreflect.ProtoMessage Options⁔(/*this*/ ref EnumValue ed) {
    var f = ed.L1.Options; if (f != nil) {
        return f();
    }
    return descopts.EnumValue;
}
internal static protoreflect.EnumNumber Number⁔(/*this*/ ref EnumValue ed) { return ed.L1.Number; }
internal static partial void Format⁔(/*this*/ ж<EnumValue> Ꮡed, fmt.State s, rune r) { descfmt.FormatDesc(s, r, new EnumValueжDescriptor(Ꮡed)); }
internal static void ProtoType⁔(/*this*/ ref EnumValue ed, protoreflect.EnumValueDescriptor _) { }

partial struct Message {
    /*embed*/ public Base Base;
    public MessageL1 L1;
    public ж<MessageL2> L2;
}

partial struct MessageL1 {
    public Enums Enums;
    public Messages Messages;
    public Extensions Extensions;
    public EditionFeatures EditionFeatures;
    public int32 Visibility;
    public bool IsMapEntry;
    public bool IsMessageSet;
}

partial struct MessageL2 {
    public Func<protoreflect.ProtoMessage> Options;
    public Fields Fields;
    public Oneofs Oneofs;
    public Names ReservedNames;
    public FieldRanges ReservedRanges;
    public FieldNumbers RequiredNumbers;
    public FieldRanges ExtensionRanges;
    public slice<Func<protoreflect.ProtoMessage>> ExtensionRangeOptions;
}

partial struct Field {
    /*embed*/ public Base Base;
    public FieldL1 L1;
}

partial struct FieldL1 {
    public Func<protoreflect.ProtoMessage> Options;
    public protowire.Number Number;
    public protoreflect.Cardinality Cardinality;
    public protoreflect.Kind Kind;
    public stringName StringName;
    public bool IsProto3Optional;
    public bool IsLazy;
    public defaultValue Default;
    public protoreflect.OneofDescriptor ContainingOneof;
    public protoreflect.EnumDescriptor Enum;
    public protoreflect.MessageDescriptor Message;
    public EditionFeatures EditionFeatures;
}

partial struct Oneof {
    /*embed*/ public Base Base;
    public OneofL1 L1;
}

partial struct OneofL1 {
    public Func<protoreflect.ProtoMessage> Options;
    public OneofFields Fields;
    public EditionFeatures EditionFeatures;
}

internal static partial protoreflect.ProtoMessage Options⁔(/*this*/ ref Message md) {
    var f = md.lazyInit().Options; if (f != nil) {
        return f();
    }
    return descopts.Message;
}
internal static bool IsMapEntry⁔(/*this*/ ref Message md) { return md.L1.IsMapEntry; }
internal static protoreflect.FieldDescriptors Fields⁔(/*this*/ ref Message md) { return new FieldsжFieldDescriptors(md.lazyInit().ᏑFields); }
internal static protoreflect.OneofDescriptors Oneofs⁔(/*this*/ ref Message md) { return new OneofsжOneofDescriptors(md.lazyInit().ᏑOneofs); }
internal static protoreflect.Names ReservedNames⁔(/*this*/ ref Message md) { return new NamesжNames(md.lazyInit().ᏑReservedNames); }
internal static protoreflect.FieldRanges ReservedRanges⁔(/*this*/ ref Message md) { return new FieldRangesжFieldRanges(md.lazyInit().ᏑReservedRanges); }
internal static protoreflect.FieldNumbers RequiredNumbers⁔(/*this*/ ref Message md) { return new FieldNumbersжFieldNumbers(md.lazyInit().ᏑRequiredNumbers); }
internal static protoreflect.FieldRanges ExtensionRanges⁔(/*this*/ ref Message md) { return new FieldRangesжFieldRanges(md.lazyInit().ᏑExtensionRanges); }
internal static partial protoreflect.ProtoMessage ExtensionRangeOptions⁔(/*this*/ ref Message md, nint i) {
    var f = md.lazyInit().ExtensionRangeOptions[i]; if (f != nil) {
        return f();
    }
    return descopts.ExtensionRange;
}
internal static protoreflect.EnumDescriptors Enums⁔(/*this*/ ж<Message> Ꮡmd) { return new EnumsжEnumDescriptors(Ꮡmd.ᏑL1.ᏑEnums); }
internal static protoreflect.MessageDescriptors Messages⁔(/*this*/ ж<Message> Ꮡmd) { return new MessagesжMessageDescriptors(Ꮡmd.ᏑL1.ᏑMessages); }
internal static protoreflect.ExtensionDescriptors Extensions⁔(/*this*/ ж<Message> Ꮡmd) { return new ExtensionsжExtensionDescriptors(Ꮡmd.ᏑL1.ᏑExtensions); }
internal static void ProtoType⁔(/*this*/ ref Message md, protoreflect.MessageDescriptor _) { }
internal static partial void Format⁔(/*this*/ ж<Message> Ꮡmd, fmt.State s, rune r) { descfmt.FormatDesc(s, r, new MessageжDescriptor(Ꮡmd)); }

internal static int32 Visibility⁔(/*this*/ ref Message md) { return md.L1.Visibility; }

internal static ж<MessageL2> lazyInit⁔(/*this*/ ref Message md) {
    md.L0.ParentFile.lazyInit();
    return md.L2;
}

internal static bool IsMessageSet⁔(/*this*/ ref Message md) {
    return md.L1.IsMessageSet;
}

internal static partial protoreflect.ProtoMessage Options⁔(/*this*/ ref Field fd) {
    var f = fd.L1.Options; if (f != nil) {
        return f();
    }
    return descopts.Field;
}
internal static protowire.Number Number⁔(/*this*/ ref Field fd) { return fd.L1.Number; }
internal static protoreflect.Cardinality Cardinality⁔(/*this*/ ref Field fd) { return fd.L1.Cardinality; }
internal static protoreflect.Kind Kind⁔(/*this*/ ref Field fd) {
    return fd.L1.Kind;
}
internal static bool HasJSONName⁔(/*this*/ ref Field fd) { return fd.L1.StringName.hasJSON; }
internal static @string JSONName⁔(/*this*/ ж<Field> Ꮡfd) { return Ꮡfd.ᏑL1.ᏑStringName.getJSON(new FieldжFieldDescriptor(Ꮡfd)); }
internal static @string TextName⁔(/*this*/ ж<Field> Ꮡfd) { return Ꮡfd.ᏑL1.ᏑStringName.getText(new FieldжFieldDescriptor(Ꮡfd)); }
internal static bool HasPresence⁔(/*this*/ ref Field fd) {
    if (fd.L1.Cardinality == protoreflect.Repeated) {
        return false;
    }
    return fd.IsExtension() || fd.L1.EditionFeatures.IsFieldPresence || fd.L1.Message != nil || fd.L1.ContainingOneof != nil;
}
internal static bool HasOptionalKeyword⁔(/*this*/ ref Field fd) {
    return (fd.L0.ParentFile.L1.Syntax == protoreflect.Proto2 && fd.L1.Cardinality == protoreflect.Optional && fd.L1.ContainingOneof == nil) || fd.L1.IsProto3Optional;
}
internal static bool IsPacked⁔(/*this*/ ref Field fd) {
    if (fd.L1.Cardinality != protoreflect.Repeated) {
        return false;
    }
    switch (fd.L1.Kind) {
    case var ᴛ when ᴛ == protoreflect.StringKind || ᴛ == protoreflect.BytesKind || ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
        return false;
    }}

    return fd.L1.EditionFeatures.IsPacked;
}
internal static bool IsExtension⁔(/*this*/ ref Field fd) { return false; }
internal static bool IsWeak⁔(/*this*/ ref Field fd) { return false; }
internal static bool IsLazy⁔(/*this*/ ref Field fd) { return fd.L1.IsLazy; }
internal static bool IsList⁔(/*this*/ ref Field fd) { return fd.Cardinality() == protoreflect.Repeated && !fd.IsMap(); }
internal static partial bool IsMap⁔(/*this*/ ref Field fd) { return fd.Message() != nil && fd.Message().IsMapEntry(); }
internal static partial protoreflect.FieldDescriptor MapKey⁔(/*this*/ ref Field fd) {
    if (!fd.IsMap()) {
        return default;
    }
    return fd.Message().Fields().ByNumber(genid.MapEntry_Key_field_number);
}
internal static partial protoreflect.FieldDescriptor MapValue⁔(/*this*/ ref Field fd) {
    if (!fd.IsMap()) {
        return default;
    }
    return fd.Message().Fields().ByNumber(genid.MapEntry_Value_field_number);
}
internal static bool HasDefault⁔(/*this*/ ref Field fd) { return fd.L1.Default.has; }

internal static protoreflect.Value Default⁔(/*this*/ ж<Field> Ꮡfd) {
    ref var fd = ref Ꮡfd.DerefOrNull();

    return fd.L1.Default.get(new FieldжFieldDescriptor(Ꮡfd));
}

internal static protoreflect.EnumValueDescriptor DefaultEnumValue⁔(/*this*/ ref Field fd) { return fd.L1.Default.@enum; }
internal static protoreflect.OneofDescriptor ContainingOneof⁔(/*this*/ ref Field fd) { return fd.L1.ContainingOneof; }
internal static protoreflect.MessageDescriptor ContainingMessage⁔(/*this*/ ref Field fd) {
    return fd.L0.Parent._<protoreflect.MessageDescriptor>();
}
internal static protoreflect.EnumDescriptor Enum⁔(/*this*/ ref Field fd) {
    return fd.L1.Enum;
}
internal static protoreflect.MessageDescriptor Message⁔(/*this*/ ref Field fd) {
    return fd.L1.Message;
}
internal static partial bool IsMapEntry⁔(/*this*/ ref Field fd) {
    var (parent, ok) = fd.L0.Parent._<protoreflect.MessageDescriptor>(ᐧ);
    return ok && parent.IsMapEntry();
}
internal static partial void Format⁔(/*this*/ ж<Field> Ꮡfd, fmt.State s, rune r) { descfmt.FormatDesc(s, r, new FieldжDescriptor(Ꮡfd)); }
internal static void ProtoType⁔(/*this*/ ref Field fd, protoreflect.FieldDescriptor _) { }

internal static bool EnforceUTF8⁔(/*this*/ ref Field fd) {
    return fd.L1.EditionFeatures.IsUTF8Validated;
}

internal static partial bool IsSynthetic⁔(/*this*/ ref Oneof od) {
    return od.L0.ParentFile.L1.Syntax == protoreflect.Proto3 && len(od.L1.Fields.List) == 1 && od.L1.Fields.List[0].HasOptionalKeyword();
}
internal static partial protoreflect.ProtoMessage Options⁔(/*this*/ ref Oneof od) {
    var f = od.L1.Options; if (f != nil) {
        return f();
    }
    return descopts.Oneof;
}
internal static protoreflect.FieldDescriptors Fields⁔(/*this*/ ж<Oneof> Ꮡod) { return new OneofFieldsжFieldDescriptors(Ꮡod.ᏑL1.ᏑFields); }
internal static partial void Format⁔(/*this*/ ж<Oneof> Ꮡod, fmt.State s, rune r) { descfmt.FormatDesc(s, r, new OneofжDescriptor(Ꮡod)); }
internal static void ProtoType⁔(/*this*/ ref Oneof od, protoreflect.OneofDescriptor _) { }

partial struct Extension {
    /*embed*/ public Base Base;
    public ExtensionL1 L1;
    public ж<ExtensionL2> L2;
}

partial struct ExtensionL1 {
    public protowire.Number Number;
    public protoreflect.MessageDescriptor Extendee;
    public protoreflect.Cardinality Cardinality;
    public protoreflect.Kind Kind;
    public bool IsLazy;
    public EditionFeatures EditionFeatures;
}

partial struct ExtensionL2 {
    public Func<protoreflect.ProtoMessage> Options;
    public stringName StringName;
    public bool IsProto3Optional;
    public defaultValue Default;
    public protoreflect.EnumDescriptor Enum;
    public protoreflect.MessageDescriptor Message;
}

internal static partial protoreflect.ProtoMessage Options⁔(/*this*/ ref Extension xd) {
    var f = xd.lazyInit().Options; if (f != nil) {
        return f();
    }
    return descopts.Field;
}
internal static protowire.Number Number⁔(/*this*/ ref Extension xd) { return xd.L1.Number; }
internal static protoreflect.Cardinality Cardinality⁔(/*this*/ ref Extension xd) { return xd.L1.Cardinality; }
internal static protoreflect.Kind Kind⁔(/*this*/ ref Extension xd) { return xd.L1.Kind; }
internal static bool HasJSONName⁔(/*this*/ ref Extension xd) { return xd.lazyInit().StringName.hasJSON; }

internal static @string JSONName⁔(/*this*/ ж<Extension> Ꮡxd) {
    ref var xd = ref Ꮡxd.DerefOrNull();

    return xd.lazyInit().ᏑStringName.getJSON(new ExtensionжFieldDescriptor(Ꮡxd));
}

internal static @string TextName⁔(/*this*/ ж<Extension> Ꮡxd) {
    ref var xd = ref Ꮡxd.DerefOrNull();

    return xd.lazyInit().ᏑStringName.getText(new ExtensionжFieldDescriptor(Ꮡxd));
}

internal static bool HasPresence⁔(/*this*/ ref Extension xd) { return xd.L1.Cardinality != protoreflect.Repeated; }
internal static bool HasOptionalKeyword⁔(/*this*/ ref Extension xd) {
    return (xd.L0.ParentFile.L1.Syntax == protoreflect.Proto2 && xd.L1.Cardinality == protoreflect.Optional) || xd.lazyInit().IsProto3Optional;
}
internal static bool IsPacked⁔(/*this*/ ref Extension xd) {
    if (xd.L1.Cardinality != protoreflect.Repeated) {
        return false;
    }
    switch (xd.L1.Kind) {
    case var ᴛ when ᴛ == protoreflect.StringKind || ᴛ == protoreflect.BytesKind || ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
        return false;
    }}

    return xd.L1.EditionFeatures.IsPacked;
}
internal static bool IsExtension⁔(/*this*/ ref Extension xd) { return true; }
internal static bool IsWeak⁔(/*this*/ ref Extension xd) { return false; }
internal static bool IsLazy⁔(/*this*/ ref Extension xd) { return xd.L1.IsLazy; }
internal static bool IsList⁔(/*this*/ ref Extension xd) { return xd.Cardinality() == protoreflect.Repeated; }
internal static bool IsMap⁔(/*this*/ ref Extension xd) { return false; }
internal static protoreflect.FieldDescriptor MapKey⁔(/*this*/ ref Extension xd) { return default; }
internal static protoreflect.FieldDescriptor MapValue⁔(/*this*/ ref Extension xd) { return default; }
internal static bool HasDefault⁔(/*this*/ ref Extension xd) { return xd.lazyInit().Default.has; }

internal static protoreflect.Value Default⁔(/*this*/ ж<Extension> Ꮡxd) {
    ref var xd = ref Ꮡxd.DerefOrNull();

    return xd.lazyInit().ᏑDefault.get(new ExtensionжFieldDescriptor(Ꮡxd));
}

internal static protoreflect.EnumValueDescriptor DefaultEnumValue⁔(/*this*/ ref Extension xd) {
    return xd.lazyInit().Default.@enum;
}
internal static protoreflect.OneofDescriptor ContainingOneof⁔(/*this*/ ref Extension xd) { return default; }
internal static protoreflect.MessageDescriptor ContainingMessage⁔(/*this*/ ref Extension xd) { return xd.L1.Extendee; }
internal static protoreflect.EnumDescriptor Enum⁔(/*this*/ ref Extension xd) { return xd.lazyInit().Enum; }
internal static protoreflect.MessageDescriptor Message⁔(/*this*/ ref Extension xd) { return xd.lazyInit().Message; }
internal static partial void Format⁔(/*this*/ ж<Extension> Ꮡxd, fmt.State s, rune r) { descfmt.FormatDesc(s, r, new ExtensionжDescriptor(Ꮡxd)); }
internal static void ProtoType⁔(/*this*/ ref Extension xd, protoreflect.FieldDescriptor _) { }
internal static void ProtoInternal⁔(/*this*/ ref Extension xd, pragma.DoNotImplement _) { }
internal static ж<ExtensionL2> lazyInit⁔(/*this*/ ref Extension xd) {
    xd.L0.ParentFile.lazyInit();
    return xd.L2;
}

partial struct Service {
    /*embed*/ public Base Base;
    public ServiceL1 L1;
    public ж<ServiceL2> L2;
}

partial struct ServiceL1 {
}

partial struct ServiceL2 {
    public Func<protoreflect.ProtoMessage> Options;
    public Methods Methods;
}

partial struct Method {
    /*embed*/ public Base Base;
    public MethodL1 L1;
}

partial struct MethodL1 {
    public Func<protoreflect.ProtoMessage> Options;
    public protoreflect.MessageDescriptor Input;
    public protoreflect.MessageDescriptor Output;
    public bool IsStreamingClient;
    public bool IsStreamingServer;
}

internal static partial protoreflect.ProtoMessage Options⁔(/*this*/ ref Service sd) {
    var f = sd.lazyInit().Options; if (f != nil) {
        return f();
    }
    return descopts.Service;
}
internal static protoreflect.MethodDescriptors Methods⁔(/*this*/ ref Service sd) { return new MethodsжMethodDescriptors(sd.lazyInit().ᏑMethods); }
internal static partial void Format⁔(/*this*/ ж<Service> Ꮡsd, fmt.State s, rune r) { descfmt.FormatDesc(s, r, new ServiceжDescriptor(Ꮡsd)); }
internal static void ProtoType⁔(/*this*/ ref Service sd, protoreflect.ServiceDescriptor _) { }
internal static void ProtoInternal⁔(/*this*/ ref Service sd, pragma.DoNotImplement _) { }
internal static ж<ServiceL2> lazyInit⁔(/*this*/ ref Service sd) {
    sd.L0.ParentFile.lazyInit();
    return sd.L2;
}

internal static partial protoreflect.ProtoMessage Options⁔(/*this*/ ref Method md) {
    var f = md.L1.Options; if (f != nil) {
        return f();
    }
    return descopts.Method;
}
internal static protoreflect.MessageDescriptor Input⁔(/*this*/ ref Method md) { return md.L1.Input; }
internal static protoreflect.MessageDescriptor Output⁔(/*this*/ ref Method md) { return md.L1.Output; }
internal static bool IsStreamingClient⁔(/*this*/ ref Method md) { return md.L1.IsStreamingClient; }
internal static bool IsStreamingServer⁔(/*this*/ ref Method md) { return md.L1.IsStreamingServer; }
internal static partial void Format⁔(/*this*/ ж<Method> Ꮡmd, fmt.State s, rune r) { descfmt.FormatDesc(s, r, new MethodжDescriptor(Ꮡmd)); }
internal static void ProtoType⁔(/*this*/ ref Method md, protoreflect.MethodDescriptor _) { }
internal static void ProtoInternal⁔(/*this*/ ref Method md, pragma.DoNotImplement _) { }

public static ж<File> SurrogateProto2 = Ꮡ(new File(L1: new FileL1(Syntax: protoreflect.Proto2), L2: Ꮡ(new FileL2())));
public static ж<File> SurrogateProto3 = Ꮡ(new File(L1: new FileL1(Syntax: protoreflect.Proto3), L2: Ꮡ(new FileL2())));
[GoLazy] partial class lazyᴛSurrogateEdition2023 { public static ж<File> SurrogateEdition2023 = Ꮡ(new File(L1: new FileL1(Syntax: protoreflect.Editions, Edition: Edition2023), L2: Ꮡ(new FileL2()))); }

partial struct Base {
    public BaseL0 L0;
}

partial struct BaseL0 {
    public protoreflect.FullName FullName;
    public ж<File> ParentFile;
    public protoreflect.Descriptor Parent;
    public nint Index;
}

internal static protoreflect.Name Name⁔(/*this*/ ref Base d) { return d.L0.FullName.Name(); }
internal static protoreflect.FullName FullName⁔(/*this*/ ref Base d) { return d.L0.FullName; }
internal static protoreflect.FileDescriptor ParentFile⁔(/*this*/ ref Base d) {
    if (d.L0.ParentFile == SurrogateProto2 || d.L0.ParentFile == SurrogateProto3) {
        return default;
    }
    return new FileжFileDescriptor(d.L0.ParentFile);
}
internal static protoreflect.Descriptor Parent⁔(/*this*/ ref Base d) { return d.L0.Parent; }
internal static nint Index⁔(/*this*/ ref Base d) { return d.L0.Index; }
internal static protoreflect.Syntax Syntax⁔(/*this*/ ref Base d) { return d.L0.ParentFile.Syntax(); }
internal static bool IsPlaceholder⁔(/*this*/ ref Base d) { return false; }
internal static void ProtoInternal⁔(/*this*/ ref Base d, pragma.DoNotImplement _) { }

public partial struct stringName {
    internal bool hasJSON;
    internal sync.Once once;
    internal @string nameJSON;
    internal @string nameText;
}

internal static void InitJSON⁔(/*this*/ ref stringName s, @string name) {
    s.hasJSON = true;
    s.nameJSON = name;
}

internal static partial bool isGroupLike(protoreflect.FieldDescriptor fd) {
    if (fd.Kind() != protoreflect.GroupKind) {
        return false;
    }

    if (strings.ToLower((@string)fd.Message().Name()) != ((@string)fd.Name())) {
        return false;
    }

    if (!AreEqual(fd.Message().ParentFile(), fd.ParentFile())) {
        return false;
    }

    if (fd.IsExtension()) {
        return AreEqual(fd.Parent(), fd.Message().Parent());
    }
    return AreEqual(fd.ContainingMessage(), fd.Message().Parent());
}

internal static ж<stringName> lazyInit⁔(/*this*/ ж<stringName> Ꮡs, protoreflect.FieldDescriptor fd) {
    Ꮡs.Ꮡonce.Do([GoFunc("(*stringName).lazyInit.func1")] () => {
        if (fd.IsExtension()) {
            @string name = default;
            if (messageset.IsMessageSetExtension(fd)) {
                name = (@string)("["u8 + fd.FullName().Parent() + "]"u8);
            } else {
                name = (@string)("["u8 + fd.FullName() + "]"u8);
            }
            Ꮡs.Value.nameJSON = name;
            Ꮡs.Value.nameText = name;
        } else {
            if (!Ꮡs.Value.hasJSON) {
                Ꮡs.Value.nameJSON = strs.JSONCamelCase((@string)fd.Name());
            }

            Ꮡs.Value.nameText = (@string)fd.Name();
            if (isGroupLike(fd)) {
                Ꮡs.Value.nameText = (@string)fd.Message().Name();
            }
        }
    });
    return Ꮡs;
}

internal static @string getJSON⁔(/*this*/ ж<stringName> Ꮡs, protoreflect.FieldDescriptor fd) { return Ꮡs.lazyInit(fd).nameJSON; }
internal static @string getText⁔(/*this*/ ж<stringName> Ꮡs, protoreflect.FieldDescriptor fd) { return Ꮡs.lazyInit(fd).nameText; }

public static defaultValue DefaultValue(protoreflect.Value v, protoreflect.EnumValueDescriptor ev) {
    var dv = new defaultValue(has: v.IsValid(), val: v, @enum: ev);
    var (b, ok) = v.Interface()._<slice<byte>>(ᐧ); if (ok) {
        dv.bytes = appendꓸꓸꓸ(slice<byte>(default), b);
    }
    return dv;
}

internal static partial defaultValue unmarshalDefault(slice<byte> b, protoreflect.Kind k, ж<File> pf, protoreflect.EnumDescriptor ed) {
    protoreflect.EnumValueDescriptors evs = default;
    if (k == protoreflect.EnumKind) {
        var (e, ok) = ed._<ж<Enum>>(ᐧ); if (ok && e.L0.ParentFile == pf) {
            evs = new EnumValuesжEnumValueDescriptors(e.L2.ᏑValues);
        } else {
            evs = ed.Values();
        }

        if (ed.IsPlaceholder() && ((protoreflect.Name)b).IsValid()) {
            var vΔ1 = protoreflect.ValueOfEnum(0);
            PlaceholderEnumValue evΔ1 = (PlaceholderEnumValue)(@string)ed.FullName().Parent().Append((protoreflect.Name)b);
            return DefaultValue(vΔ1, evΔ1);
        }
    }

    var (v, ev, err) = defval.Unmarshal((@string)b, k, evs, defval.Descriptor);
    if (err != nil) {
        throw panic(err);
    }
    return DefaultValue(v, ev);
}

public partial struct defaultValue {
    internal bool has;
    internal protoreflect.Value val;
    internal protoreflect.EnumValueDescriptor @enum;
    internal slice<byte> bytes;
}

internal static protoreflect.Value get⁔(/*this*/ ref defaultValue dv, protoreflect.FieldDescriptor fd) {
    if (!dv.has) {
        if (fd.Cardinality() == protoreflect.Repeated) {
            return new protoreflect.Value();
        }
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.BoolKind: {
            return protoreflect.ValueOfBool(false);
        }
        case var ᴛ when ᴛ == protoreflect.Int32Kind || ᴛ == protoreflect.Sint32Kind || ᴛ == protoreflect.Sfixed32Kind: {
            return protoreflect.ValueOfInt32(0);
        }
        case var ᴛ when ᴛ == protoreflect.Int64Kind || ᴛ == protoreflect.Sint64Kind || ᴛ == protoreflect.Sfixed64Kind: {
            return protoreflect.ValueOfInt64(0);
        }
        case var ᴛ when ᴛ == protoreflect.Uint32Kind || ᴛ == protoreflect.Fixed32Kind: {
            return protoreflect.ValueOfUint32(0);
        }
        case var ᴛ when ᴛ == protoreflect.Uint64Kind || ᴛ == protoreflect.Fixed64Kind: {
            return protoreflect.ValueOfUint64(0);
        }
        case var ᴛ when ᴛ == protoreflect.FloatKind: {
            return protoreflect.ValueOfFloat32(0F);
        }
        case var ᴛ when ᴛ == protoreflect.DoubleKind: {
            return protoreflect.ValueOfFloat64(0D);
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            return protoreflect.ValueOfString("");
        }
        case var ᴛ when ᴛ == protoreflect.BytesKind: {
            return protoreflect.ValueOfBytes(default);
        }
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            var evs = fd.Enum().Values(); if (evs.Len() > 0) {
                return protoreflect.ValueOfEnum(evs.Get(0).Number());
            }
            return protoreflect.ValueOfEnum(0);
        }}

    }

    if (len(dv.bytes) > 0 && ((dv.val.Bytes()) is var evalᴛ1 && !bytes.Equal(dv.bytes, evalᴛ1))) {
        throw panic(fmt.Sprintf("detected mutation on the default bytes for %v"u8, fd.FullName()));
    }
    return dv.val;
}

} // end filedesc_package
