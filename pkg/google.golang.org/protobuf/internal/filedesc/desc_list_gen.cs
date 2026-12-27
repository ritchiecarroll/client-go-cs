// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using strings = strings_package;
using sync = sync_package;
using descfmt = global::go.google.golang.org.protobuf.@internal.descfmt_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class filedesc_package {

partial struct Enums {
    public slice<Enum> List;
    internal sync.Once once;
    internal map<protoreflect.Name, ж<Enum>> byName;
}

internal static nint Len⁔(/*this*/ ref Enums p) {
    return len(p.List);
}
internal static protoreflect.EnumDescriptor Get⁔(/*this*/ ref Enums p, nint i) {
    return new EnumжEnumDescriptor(Ꮡ(p.List, i));
}
internal static protoreflect.EnumDescriptor ByName⁔(/*this*/ ж<Enums> Ꮡp, protoreflect.Name s) {
    var d = Ꮡp.lazyInit().byName[s]; if (d != nil) {
        return new EnumжEnumDescriptor(d);
    }
    return default;
}
internal static partial void Format⁔(/*this*/ ж<Enums> Ꮡp, fmt.State s, rune r) {
    descfmt.FormatList(s, r, new Enumsжlist(Ꮡp));
}
internal static void ProtoInternal⁔(/*this*/ ref Enums p, pragma.DoNotImplement _) { }
internal static ж<Enums> lazyInit⁔(/*this*/ ж<Enums> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*Enums).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.byName = new map<protoreflect.Name, ж<Enum>>(len(Ꮡp.Value.List));
            foreach (var i in range(len(Ꮡp.Value.List))) {
                var d = Ꮡ(Ꮡp.Value.List, i);
                var evalᴛ1 = d.of(Enum.ᏑBase).Name();
                var (_, ok) = Ꮡp.Value.byName[evalᴛ1, ꟷ]; if (!ok) {
                    var evalᴛ2 = d.of(Enum.ᏑBase).Name();
                    Ꮡp.Value.byName[evalᴛ2] = d;
                }
            }
        }
    });
    return Ꮡp;
}

partial struct EnumValues {
    public slice<EnumValue> List;
    internal sync.Once once;
    internal map<protoreflect.Name, ж<EnumValue>> byName;
    internal map<protoreflect.EnumNumber, ж<EnumValue>> byNum;
}

internal static nint Len⁔(/*this*/ ref EnumValues p) {
    return len(p.List);
}
internal static protoreflect.EnumValueDescriptor Get⁔(/*this*/ ref EnumValues p, nint i) {
    return new EnumValueжEnumValueDescriptor(Ꮡ(p.List, i));
}
internal static protoreflect.EnumValueDescriptor ByName⁔(/*this*/ ж<EnumValues> Ꮡp, protoreflect.Name s) {
    var d = Ꮡp.lazyInit().byName[s]; if (d != nil) {
        return new EnumValueжEnumValueDescriptor(d);
    }
    return default;
}
internal static protoreflect.EnumValueDescriptor ByNumber⁔(/*this*/ ж<EnumValues> Ꮡp, protoreflect.EnumNumber n) {
    var d = Ꮡp.lazyInit().byNum[n]; if (d != nil) {
        return new EnumValueжEnumValueDescriptor(d);
    }
    return default;
}
internal static partial void Format⁔(/*this*/ ж<EnumValues> Ꮡp, fmt.State s, rune r) {
    descfmt.FormatList(s, r, new EnumValuesжlist(Ꮡp));
}
internal static void ProtoInternal⁔(/*this*/ ref EnumValues p, pragma.DoNotImplement _) { }
internal static ж<EnumValues> lazyInit⁔(/*this*/ ж<EnumValues> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*EnumValues).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.byName = new map<protoreflect.Name, ж<EnumValue>>(len(Ꮡp.Value.List));
            Ꮡp.Value.byNum = new map<protoreflect.EnumNumber, ж<EnumValue>>(len(Ꮡp.Value.List));
            foreach (var i in range(len(Ꮡp.Value.List))) {
                var d = Ꮡ(Ꮡp.Value.List, i);
                {
                    var evalᴛ1 = d.of(EnumValue.ᏑBase).Name();
                    var (_, ok) = Ꮡp.Value.byName[evalᴛ1, ꟷ]; if (!ok) {
                        var evalᴛ2 = d.of(EnumValue.ᏑBase).Name();
                        Ꮡp.Value.byName[evalᴛ2] = d;
                    }
                }
                {
                    var evalᴛ3 = d.Number();
                    var (_, ok) = Ꮡp.Value.byNum[evalᴛ3, ꟷ]; if (!ok) {
                        var evalᴛ4 = d.Number();
                        Ꮡp.Value.byNum[evalᴛ4] = d;
                    }
                }
            }
        }
    });
    return Ꮡp;
}

partial struct Messages {
    [global::go.golib.GoTwinField(typeof(slice<Message>), "List")] internal global::go.golib.GoSliceCell ᵂList;
    public slice<Message> List { readonly get => global::go.golib.GoTwin.Slice<Message>(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in ᵂList)); set => global::go.golib.GoTwin.Slice<Message>(ref ᵂList) = value; }
    internal sync.Once once;
    internal map<protoreflect.Name, ж<Message>> byName;
}

internal static nint Len⁔(/*this*/ ref Messages p) {
    return len(p.List);
}
internal static protoreflect.MessageDescriptor Get⁔(/*this*/ ref Messages p, nint i) {
    return new MessageжMessageDescriptor(Ꮡ(p.List, i));
}
internal static protoreflect.MessageDescriptor ByName⁔(/*this*/ ж<Messages> Ꮡp, protoreflect.Name s) {
    var d = Ꮡp.lazyInit().byName[s]; if (d != nil) {
        return new MessageжMessageDescriptor(d);
    }
    return default;
}
internal static partial void Format⁔(/*this*/ ж<Messages> Ꮡp, fmt.State s, rune r) {
    descfmt.FormatList(s, r, new Messagesжlist(Ꮡp));
}
internal static void ProtoInternal⁔(/*this*/ ref Messages p, pragma.DoNotImplement _) { }
internal static ж<Messages> lazyInit⁔(/*this*/ ж<Messages> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*Messages).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.byName = new map<protoreflect.Name, ж<Message>>(len(Ꮡp.Value.List));
            foreach (var i in range(len(Ꮡp.Value.List))) {
                var d = Ꮡ(Ꮡp.Value.List, i);
                var evalᴛ1 = d.of(Message.ᏑBase).Name();
                var (_, ok) = Ꮡp.Value.byName[evalᴛ1, ꟷ]; if (!ok) {
                    var evalᴛ2 = d.of(Message.ᏑBase).Name();
                    Ꮡp.Value.byName[evalᴛ2] = d;
                }
            }
        }
    });
    return Ꮡp;
}

partial struct Fields {
    public slice<Field> List;
    internal sync.Once once;
    internal map<protoreflect.Name, ж<Field>> byName;
    internal map<@string, ж<Field>> byJSON;
    internal map<@string, ж<Field>> byText;
    internal map<protowire.Number, ж<Field>> byNum;
}

internal static nint Len⁔(/*this*/ ref Fields p) {
    return len(p.List);
}
internal static protoreflect.FieldDescriptor Get⁔(/*this*/ ref Fields p, nint i) {
    return new FieldжFieldDescriptor(Ꮡ(p.List, i));
}
internal static protoreflect.FieldDescriptor ByName⁔(/*this*/ ж<Fields> Ꮡp, protoreflect.Name s) {
    var d = Ꮡp.lazyInit().byName[s]; if (d != nil) {
        return new FieldжFieldDescriptor(d);
    }
    return default;
}
internal static protoreflect.FieldDescriptor ByJSONName⁔(/*this*/ ж<Fields> Ꮡp, @string s) {
    var d = Ꮡp.lazyInit().byJSON[s]; if (d != nil) {
        return new FieldжFieldDescriptor(d);
    }
    return default;
}
internal static protoreflect.FieldDescriptor ByTextName⁔(/*this*/ ж<Fields> Ꮡp, @string s) {
    var d = Ꮡp.lazyInit().byText[s]; if (d != nil) {
        return new FieldжFieldDescriptor(d);
    }
    return default;
}
internal static protoreflect.FieldDescriptor ByNumber⁔(/*this*/ ж<Fields> Ꮡp, protowire.Number n) {
    var d = Ꮡp.lazyInit().byNum[n]; if (d != nil) {
        return new FieldжFieldDescriptor(d);
    }
    return default;
}
internal static partial void Format⁔(/*this*/ ж<Fields> Ꮡp, fmt.State s, rune r) {
    descfmt.FormatList(s, r, new Fieldsжlist(Ꮡp));
}
internal static void ProtoInternal⁔(/*this*/ ref Fields p, pragma.DoNotImplement _) { }
internal static ж<Fields> lazyInit⁔(/*this*/ ж<Fields> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*Fields).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.byName = new map<protoreflect.Name, ж<Field>>(len(Ꮡp.Value.List));
            Ꮡp.Value.byJSON = new map<@string, ж<Field>>(len(Ꮡp.Value.List));
            Ꮡp.Value.byText = new map<@string, ж<Field>>(len(Ꮡp.Value.List));
            Ꮡp.Value.byNum = new map<protowire.Number, ж<Field>>(len(Ꮡp.Value.List));
            foreach (var i in range(len(Ꮡp.Value.List))) {
                var d = Ꮡ(Ꮡp.Value.List, i);
                {
                    var evalᴛ1 = d.of(Field.ᏑBase).Name();
                    var (_, ok) = Ꮡp.Value.byName[evalᴛ1, ꟷ]; if (!ok) {
                        var evalᴛ2 = d.of(Field.ᏑBase).Name();
                        Ꮡp.Value.byName[evalᴛ2] = d;
                    }
                }
                {
                    var evalᴛ3 = d.JSONName();
                    var (_, ok) = Ꮡp.Value.byJSON[evalᴛ3, ꟷ]; if (!ok) {
                        var evalᴛ4 = d.JSONName();
                        Ꮡp.Value.byJSON[evalᴛ4] = d;
                    }
                }
                {
                    var evalᴛ5 = d.TextName();
                    var (_, ok) = Ꮡp.Value.byText[evalᴛ5, ꟷ]; if (!ok) {
                        var evalᴛ6 = d.TextName();
                        Ꮡp.Value.byText[evalᴛ6] = d;
                    }
                }
                if (isGroupLike(new FieldжFieldDescriptor(d))) {
                    @string lowerJSONName = strings.ToLower(d.JSONName());
                    if (Ꮡp.Value.byJSON[lowerJSONName, ꟷ] is not (_, true)) {
                        Ꮡp.Value.byJSON[lowerJSONName] = d;
                    }
                    @string lowerTextName = strings.ToLower(d.TextName());
                    if (Ꮡp.Value.byText[lowerTextName, ꟷ] is not (_, true)) {
                        Ꮡp.Value.byText[lowerTextName] = d;
                    }
                }
                {
                    var evalᴛ7 = d.Number();
                    var (_, ok) = Ꮡp.Value.byNum[evalᴛ7, ꟷ]; if (!ok) {
                        var evalᴛ8 = d.Number();
                        Ꮡp.Value.byNum[evalᴛ8] = d;
                    }
                }
            }
        }
    });
    return Ꮡp;
}

partial struct Oneofs {
    public slice<Oneof> List;
    internal sync.Once once;
    internal map<protoreflect.Name, ж<Oneof>> byName;
}

internal static nint Len⁔(/*this*/ ref Oneofs p) {
    return len(p.List);
}
internal static protoreflect.OneofDescriptor Get⁔(/*this*/ ref Oneofs p, nint i) {
    return new OneofжOneofDescriptor(Ꮡ(p.List, i));
}
internal static protoreflect.OneofDescriptor ByName⁔(/*this*/ ж<Oneofs> Ꮡp, protoreflect.Name s) {
    var d = Ꮡp.lazyInit().byName[s]; if (d != nil) {
        return new OneofжOneofDescriptor(d);
    }
    return default;
}
internal static partial void Format⁔(/*this*/ ж<Oneofs> Ꮡp, fmt.State s, rune r) {
    descfmt.FormatList(s, r, new Oneofsжlist(Ꮡp));
}
internal static void ProtoInternal⁔(/*this*/ ref Oneofs p, pragma.DoNotImplement _) { }
internal static ж<Oneofs> lazyInit⁔(/*this*/ ж<Oneofs> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*Oneofs).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.byName = new map<protoreflect.Name, ж<Oneof>>(len(Ꮡp.Value.List));
            foreach (var i in range(len(Ꮡp.Value.List))) {
                var d = Ꮡ(Ꮡp.Value.List, i);
                var evalᴛ1 = d.of(Oneof.ᏑBase).Name();
                var (_, ok) = Ꮡp.Value.byName[evalᴛ1, ꟷ]; if (!ok) {
                    var evalᴛ2 = d.of(Oneof.ᏑBase).Name();
                    Ꮡp.Value.byName[evalᴛ2] = d;
                }
            }
        }
    });
    return Ꮡp;
}

partial struct Extensions {
    public slice<Extension> List;
    internal sync.Once once;
    internal map<protoreflect.Name, ж<Extension>> byName;
}

internal static nint Len⁔(/*this*/ ref Extensions p) {
    return len(p.List);
}
internal static protoreflectꓸExtensionDescriptor Get⁔(/*this*/ ref Extensions p, nint i) {
    return new ExtensionжFieldDescriptor(Ꮡ(p.List, i));
}
internal static protoreflectꓸExtensionDescriptor ByName⁔(/*this*/ ж<Extensions> Ꮡp, protoreflect.Name s) {
    var d = Ꮡp.lazyInit().byName[s]; if (d != nil) {
        return new ExtensionжFieldDescriptor(d);
    }
    return default;
}
internal static partial void Format⁔(/*this*/ ж<Extensions> Ꮡp, fmt.State s, rune r) {
    descfmt.FormatList(s, r, new Extensionsжlist(Ꮡp));
}
internal static void ProtoInternal⁔(/*this*/ ref Extensions p, pragma.DoNotImplement _) { }
internal static ж<Extensions> lazyInit⁔(/*this*/ ж<Extensions> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*Extensions).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.byName = new map<protoreflect.Name, ж<Extension>>(len(Ꮡp.Value.List));
            foreach (var i in range(len(Ꮡp.Value.List))) {
                var d = Ꮡ(Ꮡp.Value.List, i);
                var evalᴛ1 = d.of(Extension.ᏑBase).Name();
                var (_, ok) = Ꮡp.Value.byName[evalᴛ1, ꟷ]; if (!ok) {
                    var evalᴛ2 = d.of(Extension.ᏑBase).Name();
                    Ꮡp.Value.byName[evalᴛ2] = d;
                }
            }
        }
    });
    return Ꮡp;
}

partial struct Services {
    public slice<Service> List;
    internal sync.Once once;
    internal map<protoreflect.Name, ж<Service>> byName;
}

internal static nint Len⁔(/*this*/ ref Services p) {
    return len(p.List);
}
internal static protoreflect.ServiceDescriptor Get⁔(/*this*/ ref Services p, nint i) {
    return new ServiceжServiceDescriptor(Ꮡ(p.List, i));
}
internal static protoreflect.ServiceDescriptor ByName⁔(/*this*/ ж<Services> Ꮡp, protoreflect.Name s) {
    var d = Ꮡp.lazyInit().byName[s]; if (d != nil) {
        return new ServiceжServiceDescriptor(d);
    }
    return default;
}
internal static partial void Format⁔(/*this*/ ж<Services> Ꮡp, fmt.State s, rune r) {
    descfmt.FormatList(s, r, new Servicesжlist(Ꮡp));
}
internal static void ProtoInternal⁔(/*this*/ ref Services p, pragma.DoNotImplement _) { }
internal static ж<Services> lazyInit⁔(/*this*/ ж<Services> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*Services).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.byName = new map<protoreflect.Name, ж<Service>>(len(Ꮡp.Value.List));
            foreach (var i in range(len(Ꮡp.Value.List))) {
                var d = Ꮡ(Ꮡp.Value.List, i);
                var evalᴛ1 = d.of(Service.ᏑBase).Name();
                var (_, ok) = Ꮡp.Value.byName[evalᴛ1, ꟷ]; if (!ok) {
                    var evalᴛ2 = d.of(Service.ᏑBase).Name();
                    Ꮡp.Value.byName[evalᴛ2] = d;
                }
            }
        }
    });
    return Ꮡp;
}

partial struct Methods {
    public slice<Method> List;
    internal sync.Once once;
    internal map<protoreflect.Name, ж<Method>> byName;
}

internal static nint Len⁔(/*this*/ ref Methods p) {
    return len(p.List);
}
internal static protoreflect.MethodDescriptor Get⁔(/*this*/ ref Methods p, nint i) {
    return new MethodжMethodDescriptor(Ꮡ(p.List, i));
}
internal static protoreflect.MethodDescriptor ByName⁔(/*this*/ ж<Methods> Ꮡp, protoreflect.Name s) {
    var d = Ꮡp.lazyInit().byName[s]; if (d != nil) {
        return new MethodжMethodDescriptor(d);
    }
    return default;
}
internal static partial void Format⁔(/*this*/ ж<Methods> Ꮡp, fmt.State s, rune r) {
    descfmt.FormatList(s, r, new Methodsжlist(Ꮡp));
}
internal static void ProtoInternal⁔(/*this*/ ref Methods p, pragma.DoNotImplement _) { }
internal static ж<Methods> lazyInit⁔(/*this*/ ж<Methods> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*Methods).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.byName = new map<protoreflect.Name, ж<Method>>(len(Ꮡp.Value.List));
            foreach (var i in range(len(Ꮡp.Value.List))) {
                var d = Ꮡ(Ꮡp.Value.List, i);
                var evalᴛ1 = d.of(Method.ᏑBase).Name();
                var (_, ok) = Ꮡp.Value.byName[evalᴛ1, ꟷ]; if (!ok) {
                    var evalᴛ2 = d.of(Method.ᏑBase).Name();
                    Ꮡp.Value.byName[evalᴛ2] = d;
                }
            }
        }
    });
    return Ꮡp;
}

} // end filedesc_package
