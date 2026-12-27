/*
Copyright 2022 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.kube_openapi.pkg.validation;

using errors = errors_package;
using strconv = strconv_package;
using jsonreference = github.com.go_openapi.jsonreference_package;
using openapi_v2 = github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using github.com.go_openapi;
using github.com.google.gnostic_models.openapiv2;
using global::go.go.yaml.@in.yaml.v3;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;

partial class spec_package {

partial interface GnosticCommonValidations {
    float64 GetMaximum();
    bool GetExclusiveMaximum();
    float64 GetMinimum();
    bool GetExclusiveMinimum();
    int64 GetMaxLength();
    int64 GetMinLength();
    @string GetPattern();
    int64 GetMaxItems();
    int64 GetMinItems();
    bool GetUniqueItems();
    float64 GetMultipleOf();
    slice<ж<openapi_v2.Any>> GetEnum();
}

internal static error FromGnostic⁔(/*this*/ ref CommonValidations k, GnosticCommonValidations g) {
    if (g == nil) {
        return default;
    }

    ref var max = ref heap<float64>(g.GetMaximum(), out var Ꮡmax);
    if (max != 0D) {
        k.Maximum = Ꮡmax;
    }

    k.ExclusiveMaximum = g.GetExclusiveMaximum();

    ref var min = ref heap<float64>(g.GetMinimum(), out var Ꮡmin);
    if (min != 0D) {
        k.Minimum = Ꮡmin;
    }

    k.ExclusiveMinimum = g.GetExclusiveMinimum();

    ref var maxLen = ref heap<int64>(g.GetMaxLength(), out var ᏑmaxLen);
    if (maxLen != 0) {
        k.MaxLength = ᏑmaxLen;
    }

    ref var minLen = ref heap<int64>(g.GetMinLength(), out var ᏑminLen);
    if (minLen != 0) {
        k.MinLength = ᏑminLen;
    }

    k.Pattern = g.GetPattern();

    ref var maxItems = ref heap<int64>(g.GetMaxItems(), out var ᏑmaxItems);
    if (maxItems != 0) {
        k.MaxItems = ᏑmaxItems;
    }

    ref var minItems = ref heap<int64>(g.GetMinItems(), out var ᏑminItems);
    if (minItems != 0) {
        k.MinItems = ᏑminItems;
    }

    k.UniqueItems = g.GetUniqueItems();

    ref var multOf = ref heap<float64>(g.GetMultipleOf(), out var ᏑmultOf);
    if (multOf != 0D) {
        k.MultipleOf = ᏑmultOf;
    }

    var enums = g.GetEnum();

    if (enums != nil) {
        k.Enum = new slice<any>(len(enums));
        foreach (var (i, v) in range(enums)) {
            if (v == nil) {
                continue;
            }

            ref var convert = ref heap<any>(out var Ꮡconvert);
            var err = v.ToRawInfo().Decode(Ꮡconvert); if (err != nil) {
                return err;
            } else {
                k.Enum[i] = convert;
            }
        }
    }

    return default;
}

partial interface GnosticSimpleSchema {
    @string ΔGetType();
    @string GetFormat();
    ж<openapi_v2.PrimitivesItems> GetItems();
    @string GetCollectionFormat();
    ж<openapi_v2.Any> GetDefault();
}

internal static partial error FromGnostic⁔(/*this*/ ref SimpleSchema k, GnosticSimpleSchema g) {
    if (g == nil) {
        return default;
    }

    k.Type = g.ΔGetType();
    k.Format = g.GetFormat();
    k.CollectionFormat = g.GetCollectionFormat();

    var items = g.GetItems();
    if (items != nil) {
        k.Items = Ꮡ(new Items());
        var err = k.Items.FromGnostic(items); if (err != nil) {
            return err;
        }
    }

    var def = g.GetDefault();
    if (def != nil) {
        ref var convert = ref heap<any>(out var Ꮡconvert);
        var err = def.ToRawInfo().Decode(Ꮡconvert); if (err != nil) {
            return err;
        } else {
            k.Default = convert;
        }
    }

    return default;
}

internal static error FromGnostic⁔(/*this*/ ref Items k, ж<openapi_v2.PrimitivesItems> Ꮡg) {
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return default;
    }

    {
        var err = k.SimpleSchema.FromGnostic(new openapi_v2_PrimitivesItemsжGnosticSimpleSchema(Ꮡg)); if (err != nil) {
            return err;
        }
    }

    {
        var err = k.CommonValidations.FromGnostic(new openapi_v2_PrimitivesItemsжGnosticCommonValidations(Ꮡg)); if (err != nil) {
            return err;
        }
    }

    {
        var err = k.VendorExtensible.FromGnostic(g.VendorExtension); if (err != nil) {
            return err;
        }
    }

    return default;
}

internal static error FromGnostic⁔(/*this*/ ref VendorExtensible k, slice<ж<openapi_v2.NamedAny>> g) {
    if (len(g) == 0) {
        return default;
    }

    k.Extensions = new Extensions(len(g));
    foreach (var (_, v) in range(g)) {
        if (v == nil) {
            continue;
        }

        if ((~v).Value == nil) {
            k.Extensions[v.Name] = default;
            continue;
        }

        ref var iface = ref heap<any>(out var Ꮡiface);
        var err = (~v).Value.ToRawInfo().Decode(Ꮡiface); if (err != nil) {
            return err;
        } else {
            k.Extensions[v.Name] = iface;
        }
    }
    return default;
}

internal static error FromGnostic⁔(/*this*/ ref Refable k, @string g) {
    return k.Ref.FromGnostic(g);
}

internal static error FromGnostic⁔(/*this*/ ref Ref k, @string g) {
    if (g == ""u8) {
        return default;
    }

    var (@ref, err) = jsonreference.New(g);
    if (err != nil) {
        return err;
    }

    k = new Ref(
        ΔRef: @ref
    );

    return default;
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref Swagger k, ж<openapi_v2.Document> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    ok = true;
    if (Ꮡg == nil) {
        return (true, default);
    }

    var errΔ1 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ1 != nil) {
        return (false, errΔ1);
    }

    var (nok, errΔ2) = k.SwaggerProps.FromGnostic(Ꮡg); if (errΔ2 != nil) {
        return (false, errΔ2);
    } else if (!nok) {
        ok = false;
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref SwaggerProps k, ж<openapi_v2.Document> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }

    ok = true;

    k.Consumes = g.Consumes;
    k.Produces = g.Produces;
    k.Schemes = g.Schemes;
    k.Swagger = g.Swagger;

    if (g.Info != nil) {
        k.Info = Ꮡ(new Info());
        var (nok, errΔ1) = k.Info.FromGnostic(g.Info); if (errΔ1 != nil) {
            return (false, errΔ1);
        } else if (!nok) {
            ok = false;
        }
    }

    k.Host = g.Host;
    k.BasePath = g.BasePath;

    if (g.Paths != nil) {
        k.Paths = Ꮡ(new Paths());
        var (nok, errΔ2) = k.Paths.FromGnostic(g.Paths); if (errΔ2 != nil) {
            return (false, errΔ2);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Definitions != nil) {
        k.Definitions = new Definitions(len(g.Definitions.AdditionalProperties));
        foreach (var (_, v) in range(g.Definitions.AdditionalProperties)) {
            if (v == nil) {
                continue;
            }
            ref var converted = ref heap<Schema>(new Schema(), out var Ꮡconverted);
            var (nok, errΔ3) = Ꮡconverted.FromGnostic((~v).Value); if (errΔ3 != nil) {
                return (false, errΔ3);
            } else if (!nok) {
                ok = false;
            }
            k.Definitions[v.Name] = converted;
        }
    }

    if (g.Parameters != nil) {
        k.Parameters = new map<@string, Parameter>(len(g.Parameters.AdditionalProperties));
        foreach (var (_, v) in range(g.Parameters.AdditionalProperties)) {
            if (v == nil) {
                continue;
            }
            var p = new Parameter();
            var (nok, errΔ4) = p.FromGnostic((~v).Value); if (errΔ4 != nil) {
                return (false, errΔ4);
            } else if (!nok) {
                ok = false;
            }

            k.Parameters[v.Name] = p;
        }
    }

    if (g.Responses != nil) {
        k.Responses = new map<@string, Response>(len(g.Responses.AdditionalProperties));

        foreach (var (_, v) in range(g.Responses.AdditionalProperties)) {
            if (v == nil) {
                continue;
            }
            var p = new Response();
            var (nok, errΔ5) = p.FromGnostic((~v).Value); if (errΔ5 != nil) {
                return (false, errΔ5);
            } else if (!nok) {
                ok = false;
            }

            k.Responses[v.Name] = p;
        }
    }

    if (g.SecurityDefinitions != nil) {
        k.SecurityDefinitions = new SecurityDefinitions(0);
        var errΔ6 = k.SecurityDefinitions.FromGnostic(g.SecurityDefinitions); if (errΔ6 != nil) {
            return (false, errΔ6);
        }
    }

    if (g.Security != nil) {
        k.Security = new slice<map<@string, slice<@string>>>(len(g.Security));
        foreach (var (i, v) in range(g.Security)) {
            if (v == nil || v.AdditionalProperties == nil) {
                continue;
            }

            k.Security[i] = new map<@string, slice<@string>>(len(v.AdditionalProperties));
            var converted = k.Security[i];
            foreach (var (_, p) in range(v.AdditionalProperties)) {
                if (p == nil) {
                    continue;
                }
                if ((~p).Value != nil) {
                    converted[p.Name] = p.Value.Value.Value.Value;
                } else {
                    converted[p.Name] = default;
                }
            }
        }
    }

    if (g.Tags != nil) {
        k.Tags = new slice<Tag>(len(g.Tags), () => new(nil));
        foreach (var (i, v) in range(g.Tags)) {
            if (v == nil) {
                continue;
            } else if (k.Tags[i].FromGnostic(v) is var (nok, errΔ7) && errΔ7 != nil) {
                return (false, errΔ7);
            } else if (!nok) {
                ok = false;
            }
        }
    }

    if (g.ExternalDocs != nil) {
        k.ExternalDocs = Ꮡ(new ExternalDocumentation());
        var (nok, errΔ8) = k.ExternalDocs.FromGnostic(g.ExternalDocs); if (errΔ8 != nil) {
            return (false, errΔ8);
        } else if (!nok) {
            ok = false;
        }
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref Info k, ж<openapi_v2.Info> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    ok = true;
    if (Ꮡg == nil) {
        return (true, default);
    }

    var errΔ1 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ1 != nil) {
        return (false, errΔ1);
    }

    var (nok, errΔ2) = k.InfoProps.FromGnostic(Ꮡg); if (errΔ2 != nil) {
        return (false, errΔ2);
    } else if (!nok) {
        ok = false;
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref InfoProps k, ж<openapi_v2.Info> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }

    ok = true;

    k.Description = g.Description;
    k.Title = g.Title;
    k.TermsOfService = g.TermsOfService;

    if (g.Contact != nil) {
        k.Contact = Ꮡ(new ContactInfo());

        var (nok, errΔ1) = k.Contact.FromGnostic(g.Contact); if (errΔ1 != nil) {
            return (false, errΔ1);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.License != nil) {
        k.License = Ꮡ(new License());
        var (nok, errΔ2) = k.License.FromGnostic(g.License); if (errΔ2 != nil) {
            return (false, errΔ2);
        } else if (!nok) {
            ok = false;
        }
    }

    k.Version = g.Version;
    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref License k, ж<openapi_v2.License> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }

    ok = true;

    k.Name = g.Name;
    k.URL = g.Url;

    if (len(g.VendorExtension) != 0) {
        ok = false;
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref ContactInfo k, ж<openapi_v2.Contact> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }

    ok = true;

    k.Name = g.Name;
    k.URL = g.Url;
    k.Email = g.Email;

    if (len(g.VendorExtension) != 0) {
        ok = false;
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref Paths k, ж<openapi_v2.Paths> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }

    ok = true;

    if (g.Path != nil) {
        k.ΔPaths = new map<@string, PathItem>(len(g.Path));
        foreach (var (_, v) in range(g.Path)) {
            if (v == nil) {
                continue;
            }

            var converted = new PathItem();
            var (nok, errΔ1) = converted.FromGnostic((~v).Value); if (errΔ1 != nil) {
                return (false, errΔ1);
            } else if (!nok) {
                ok = false;
            }

            k.ΔPaths[v.Name] = converted;
        }
    }

    var errΔ2 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ2 != nil) {
        return (false, errΔ2);
    }
    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref PathItem k, ж<openapi_v2.PathItem> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;

    var (nok, errΔ1) = k.PathItemProps.FromGnostic(Ꮡg); if (errΔ1 != nil) {
        return (false, errΔ1);
    } else if (!nok) {
        ok = false;
    }

    var errΔ2 = k.Refable.FromGnostic(g.XRef); if (errΔ2 != nil) {
        return (false, errΔ2);
    }

    var errΔ3 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ3 != nil) {
        return (false, errΔ3);
    }
    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref PathItemProps k, ж<openapi_v2.PathItem> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;
    if (g.Get != nil) {
        k.Get = Ꮡ(new Operation());
        var (nok, errΔ1) = k.Get.FromGnostic(g.Get); if (errΔ1 != nil) {
            return (false, errΔ1);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Put != nil) {
        k.Put = Ꮡ(new Operation());
        var (nok, errΔ2) = k.Put.FromGnostic(g.Put); if (errΔ2 != nil) {
            return (false, errΔ2);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Post != nil) {
        k.Post = Ꮡ(new Operation());
        var (nok, errΔ3) = k.Post.FromGnostic(g.Post); if (errΔ3 != nil) {
            return (false, errΔ3);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Delete != nil) {
        k.Delete = Ꮡ(new Operation());
        var (nok, errΔ4) = k.Delete.FromGnostic(g.Delete); if (errΔ4 != nil) {
            return (false, errΔ4);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Options != nil) {
        k.Options = Ꮡ(new Operation());
        var (nok, errΔ5) = k.Options.FromGnostic(g.Options); if (errΔ5 != nil) {
            return (false, errΔ5);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Head != nil) {
        k.Head = Ꮡ(new Operation());
        var (nok, errΔ6) = k.Head.FromGnostic(g.Head); if (errΔ6 != nil) {
            return (false, errΔ6);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Patch != nil) {
        k.Patch = Ꮡ(new Operation());
        var (nok, errΔ7) = k.Patch.FromGnostic(g.Patch); if (errΔ7 != nil) {
            return (false, errΔ7);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Parameters != nil) {
        k.Parameters = new slice<Parameter>(len(g.Parameters), () => new(nil));
        foreach (var (i, v) in range(g.Parameters)) {
            if (v == nil) {
                continue;
            } else if (k.Parameters[i].FromGnosticParametersItem(v) is var (nok, errΔ8) && errΔ8 != nil) {
                return (false, errΔ8);
            } else if (!nok) {
                ok = false;
            }
        }
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref Operation k, ж<openapi_v2.Operation> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }

    ok = true;

    var errΔ1 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ1 != nil) {
        return (false, errΔ1);
    }

    var (nok, errΔ2) = k.OperationProps.FromGnostic(Ꮡg); if (errΔ2 != nil) {
        return (false, errΔ2);
    } else if (!nok) {
        ok = false;
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref OperationProps k, ж<openapi_v2.Operation> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }

    ok = true;

    k.Description = g.Description;
    k.Consumes = g.Consumes;
    k.Produces = g.Produces;
    k.Schemes = g.Schemes;
    k.Tags = g.Tags;
    k.Summary = g.Summary;

    if (g.ExternalDocs != nil) {
        k.ExternalDocs = Ꮡ(new ExternalDocumentation());
        var (nok, errΔ1) = k.ExternalDocs.FromGnostic(g.ExternalDocs); if (errΔ1 != nil) {
            return (false, errΔ1);
        } else if (!nok) {
            ok = false;
        }
    }

    k.ID = g.OperationId;
    k.Deprecated = g.Deprecated;

    if (g.Security != nil) {
        k.Security = new slice<map<@string, slice<@string>>>(len(g.Security));
        foreach (var (i, v) in range(g.Security)) {
            if (v == nil || v.AdditionalProperties == nil) {
                continue;
            }

            k.Security[i] = new map<@string, slice<@string>>(len(v.AdditionalProperties));
            var converted = k.Security[i];
            foreach (var (_, p) in range(v.AdditionalProperties)) {
                if (p == nil) {
                    continue;
                }

                if ((~p).Value != nil) {
                    converted[p.Name] = p.Value.Value.Value.Value;
                } else {
                    converted[p.Name] = default;
                }
            }
        }
    }

    if (g.Parameters != nil) {
        k.Parameters = new slice<Parameter>(len(g.Parameters), () => new(nil));
        foreach (var (i, v) in range(g.Parameters)) {
            if (v == nil) {
                continue;
            } else if (k.Parameters[i].FromGnosticParametersItem(v) is var (nok, errΔ2) && errΔ2 != nil) {
                return (false, errΔ2);
            } else if (!nok) {
                ok = false;
            }
        }
    }

    if (g.Responses != nil) {
        k.Responses = Ꮡ(new Responses());
        var (nok, errΔ3) = k.Responses.FromGnostic(g.Responses); if (errΔ3 != nil) {
            return (false, errΔ3);
        } else if (!nok) {
            ok = false;
        }
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref Responses k, ж<openapi_v2.Responses> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;
    var errΔ1 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ1 != nil) {
        return (false, errΔ1);
    }

    var (nok, errΔ2) = k.ResponsesProps.FromGnostic(Ꮡg); if (errΔ2 != nil) {
        return (false, errΔ2);
    } else if (!nok) {
        ok = false;
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref ResponsesProps k, ж<openapi_v2.Responses> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    } else if (g.ResponseCode == nil) {
        return (ok, default);
    }

    ok = true;
    foreach (var (_, v) in range(g.ResponseCode)) {
        if (v == nil) {
            continue;
        }
        if (v.Name == "default"u8) {
            k.Default = Ꮡ(new Response());
            var (nok, errΔ1) = k.Default.FromGnosticResponseValue((~v).Value); if (errΔ1 != nil) {
                return (false, errΔ1);
            } else if (!nok) {
                ok = false;
            }
        } else if (strconv.Atoi(v.Name) is var (nk, errΔ2) && errΔ2 != nil) {
            ok = false;
        } else {
            if (k.StatusCodeResponses == nil) {
                k.StatusCodeResponses = new map<nint, Response>{};
            }

            var res = new Response();
            var (nok, errΔ3) = res.FromGnosticResponseValue((~v).Value); if (errΔ3 != nil) {
                return (false, errΔ3);
            } else if (!nok) {
                ok = false;
            }
            k.StatusCodeResponses[nk] = res;
        }
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref Response k, ж<openapi_v2.Response> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;

    var errΔ1 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ1 != nil) {
        return (false, errΔ1);
    }

    var (nok, errΔ2) = k.ResponseProps.FromGnostic(Ꮡg); if (errΔ2 != nil) {
        return (false, errΔ2);
    } else if (!nok) {
        ok = false;
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnosticResponseValue⁔(/*this*/ ref Response k, ж<openapi_v2.ResponseValue> g) {
    bool ok = default;

    ok = true;
    var @ref = g.GetJsonReference(); if (@ref != nil) {
        k.Description = @ref.Description;

        var errΔ1 = k.Refable.FromGnostic(@ref.XRef); if (errΔ1 != nil) {
            return (false, errΔ1);
        }
    } else if (k.FromGnostic(g.GetResponse()) is var (nok, errΔ2) && errΔ2 != nil) {
        return (false, errΔ2);
    } else if (!nok) {
        ok = false;
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref ResponseProps k, ж<openapi_v2.Response> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;
    k.Description = g.Description;

    if (g.Schema != nil) {
        k.Schema = Ꮡ(new Schema());
        var (nok, errΔ1) = k.Schema.FromGnosticSchemaItem(g.Schema); if (errΔ1 != nil) {
            return (false, errΔ1);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Headers != nil) {
        k.Headers = new map<@string, Header>(len(g.Headers.AdditionalProperties));
        foreach (var (_, v) in range(g.Headers.AdditionalProperties)) {
            if (v == nil) {
                continue;
            }

            var converted = new Header();
            var errΔ2 = converted.FromGnostic(v.GetValue()); if (errΔ2 != nil) {
                return (false, errΔ2);
            }

            k.Headers[v.Name] = converted;
        }
    }

    if (g.Examples != nil) {
        k.Examples = new map<@string, any>(len(g.Examples.AdditionalProperties));
        foreach (var (_, v) in range(g.Examples.AdditionalProperties)) {
            if (v == nil) {
                continue;
            } else if ((~v).Value == nil) {
                k.Examples[v.Name] = default;
                continue;
            }

            ref var iface = ref heap<any>(out var Ꮡiface);
            var errΔ3 = (~v).Value.ToRawInfo().Decode(Ꮡiface); if (errΔ3 != nil) {
                return (false, errΔ3);
            } else {
                k.Examples[v.Name] = iface;
            }
        }
    }

    return (ok, default);
}

internal static error /*err*/ FromGnostic⁔(/*this*/ ref Header k, ж<openapi_v2.Header> Ꮡg) {
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return default;
    }

    var errΔ1 = k.CommonValidations.FromGnostic(new openapi_v2_HeaderжGnosticCommonValidations(Ꮡg)); if (errΔ1 != nil) {
        return errΔ1;
    }

    var errΔ2 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ2 != nil) {
        return errΔ2;
    }

    var errΔ3 = k.SimpleSchema.FromGnostic(new openapi_v2_HeaderжGnosticSimpleSchema(Ꮡg)); if (errΔ3 != nil) {
        return errΔ3;
    }

    var errΔ4 = k.HeaderProps.FromGnostic(Ꮡg); if (errΔ4 != nil) {
        return errΔ4;
    }

    return default;
}

internal static error FromGnostic⁔(/*this*/ ref HeaderProps k, ж<openapi_v2.Header> Ꮡg) {
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return default;
    }

    k.Description = g.Description;
    return default;
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref Parameter k, ж<openapi_v2.Parameter> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;
    switch (g.Oneof.type()) {
    case ж<openapi_v2.Parameter_BodyParameter> p: {
        {
            var (nok, errΔ1) = k.ParamProps.FromGnostic(new openapi_v2_BodyParameterжGnosticCommonParamProps(p.BodyParameter)); if (errΔ1 != nil) {
                return (false, errΔ1);
            } else if (!nok) {
                ok = false;
            }
        }

        var errΔ2 = k.VendorExtensible.FromGnostic(p.BodyParameter.GetVendorExtension()); if (errΔ2 != nil) {
            return (false, errΔ2);
        }

        return (ok, default);
    }
    case ж<openapi_v2.Parameter_NonBodyParameter> p: {
        var switchᴛ1 = Ꮡg.GetNonBodyParameter().Oneof;
        switch (switchᴛ1.type()) {
        case ж<openapi_v2.NonBodyParameter_HeaderParameterSubSchema> nb: {
            {
                var (nok, errΔ3) = k.ParamProps.FromGnostic(new openapi_v2_HeaderParameterSubSchemaжGnosticCommonParamProps(nb.HeaderParameterSubSchema)); if (errΔ3 != nil) {
                    return (false, errΔ3);
                } else if (!nok) {
                    ok = false;
                }
            }

            var errΔ4 = k.SimpleSchema.FromGnostic(new openapi_v2_HeaderParameterSubSchemaжGnosticSimpleSchema(nb.HeaderParameterSubSchema)); if (errΔ4 != nil) {
                return (false, errΔ4);
            }

            var errΔ5 = k.CommonValidations.FromGnostic(new openapi_v2_HeaderParameterSubSchemaжGnosticCommonValidations(nb.HeaderParameterSubSchema)); if (errΔ5 != nil) {
                return (false, errΔ5);
            }

            var errΔ6 = k.VendorExtensible.FromGnostic(nb.HeaderParameterSubSchema.GetVendorExtension()); if (errΔ6 != nil) {
                return (false, errΔ6);
            }

            return (ok, default);
        }
        case ж<openapi_v2.NonBodyParameter_FormDataParameterSubSchema> nb: {
            {
                var (nok, errΔ7) = k.ParamProps.FromGnostic(new openapi_v2_FormDataParameterSubSchemaжGnosticCommonParamProps(nb.FormDataParameterSubSchema)); if (errΔ7 != nil) {
                    return (false, errΔ7);
                } else if (!nok) {
                    ok = false;
                }
            }

            var errΔ8 = k.SimpleSchema.FromGnostic(new openapi_v2_FormDataParameterSubSchemaжGnosticSimpleSchema(nb.FormDataParameterSubSchema)); if (errΔ8 != nil) {
                return (false, errΔ8);
            }

            var errΔ9 = k.CommonValidations.FromGnostic(new openapi_v2_FormDataParameterSubSchemaжGnosticCommonValidations(nb.FormDataParameterSubSchema)); if (errΔ9 != nil) {
                return (false, errΔ9);
            }

            var errΔ10 = k.VendorExtensible.FromGnostic(nb.FormDataParameterSubSchema.GetVendorExtension()); if (errΔ10 != nil) {
                return (false, errΔ10);
            }

            return (ok, default);
        }
        case ж<openapi_v2.NonBodyParameter_QueryParameterSubSchema> nb: {
            {
                var (nok, errΔ11) = k.ParamProps.FromGnostic(new openapi_v2_QueryParameterSubSchemaжGnosticCommonParamProps(nb.QueryParameterSubSchema)); if (errΔ11 != nil) {
                    return (false, errΔ11);
                } else if (!nok) {
                    ok = false;
                }
            }

            var errΔ12 = k.SimpleSchema.FromGnostic(new openapi_v2_QueryParameterSubSchemaжGnosticSimpleSchema(nb.QueryParameterSubSchema)); if (errΔ12 != nil) {
                return (false, errΔ12);
            }

            var errΔ13 = k.CommonValidations.FromGnostic(new openapi_v2_QueryParameterSubSchemaжGnosticCommonValidations(nb.QueryParameterSubSchema)); if (errΔ13 != nil) {
                return (false, errΔ13);
            }

            var errΔ14 = k.VendorExtensible.FromGnostic(nb.QueryParameterSubSchema.GetVendorExtension()); if (errΔ14 != nil) {
                return (false, errΔ14);
            }

            return (ok, default);
        }
        case ж<openapi_v2.NonBodyParameter_PathParameterSubSchema> nb: {
            {
                var (nok, errΔ15) = k.ParamProps.FromGnostic(new openapi_v2_PathParameterSubSchemaжGnosticCommonParamProps(nb.PathParameterSubSchema)); if (errΔ15 != nil) {
                    return (false, errΔ15);
                } else if (!nok) {
                    ok = false;
                }
            }

            var errΔ16 = k.SimpleSchema.FromGnostic(new openapi_v2_PathParameterSubSchemaжGnosticSimpleSchema(nb.PathParameterSubSchema)); if (errΔ16 != nil) {
                return (false, errΔ16);
            }

            var errΔ17 = k.CommonValidations.FromGnostic(new openapi_v2_PathParameterSubSchemaжGnosticCommonValidations(nb.PathParameterSubSchema)); if (errΔ17 != nil) {
                return (false, errΔ17);
            }

            var errΔ18 = k.VendorExtensible.FromGnostic(nb.PathParameterSubSchema.GetVendorExtension()); if (errΔ18 != nil) {
                return (false, errΔ18);
            }

            return (ok, default);
        }
        default: {
            var nb = switchᴛ1;
            return (false, errors.New("unrecognized nonbody type for Parameter"));
        }}
        break;
    }
    default: {
        var p = g.Oneof;
        return (false, errors.New("unrecognized type for Parameter"));
    }}
}

partial interface GnosticCommonParamProps {
    @string GetName();
    bool GetRequired();
    @string GetIn();
    @string GetDescription();
}

partial interface GnosticCommonParamPropsBodyParameter {
    ж<openapi_v2.Schema> GetSchema();
}

partial interface GnosticCommonParamPropsFormData {
    bool GetAllowEmptyValue();
}

internal static partial (bool ok, error err) FromGnostic⁔(/*this*/ ref ParamProps k, GnosticCommonParamProps g) {
    bool ok = default;

    ok = true;
    k.Description = g.GetDescription();
    k.In = g.GetIn();
    k.Name = g.GetName();
    k.Required = g.GetRequired();

    if (g._<GnosticCommonParamPropsFormData>(out var formDataParameter)) {
        k.AllowEmptyValue = formDataParameter.GetAllowEmptyValue();
    }

    if (g._<GnosticCommonParamPropsBodyParameter>(out var bodyParameter)) {
        if (bodyParameter.GetSchema() != nil) {
            k.Schema = Ꮡ(new Schema());
            var evalᴛ1 = bodyParameter.GetSchema();
            var (nok, errΔ1) = k.Schema.FromGnostic(evalᴛ1); if (errΔ1 != nil) {
                return (false, errΔ1);
            } else if (!nok) {
                ok = false;
            }
        }
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnosticParametersItem⁔(/*this*/ ref Parameter k, ж<openapi_v2.ParametersItem> g) {
    bool ok = default;

    if (g == nil) {
        return (true, default);
    }

    ok = true;
    var @ref = g.GetJsonReference(); if (@ref != nil) {
        k.Description = @ref.Description;

        var errΔ1 = k.Refable.FromGnostic(@ref.XRef); if (errΔ1 != nil) {
            return (false, errΔ1);
        }
    } else if (k.FromGnostic(g.GetParameter()) is var (nok, errΔ2) && errΔ2 != nil) {
        return (false, errΔ2);
    } else if (!nok) {
        ok = false;
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ж<Schema> Ꮡk, ж<openapi_v2.Schema> Ꮡg) {
    bool ok = default;
    ref var k = ref Ꮡk.DerefOrNull();
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;

    var errΔ1 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ1 != nil) {
        return (false, errΔ1);
    }

    k.Discriminator = g.Discriminator;
    k.ReadOnly = g.ReadOnly;
    k.Description = g.Description;
    if (g.ExternalDocs != nil) {
        k.ExternalDocs = Ꮡ(new ExternalDocumentation());
        var (nok, errΔ2) = k.ExternalDocs.FromGnostic(g.ExternalDocs); if (errΔ2 != nil) {
            return (false, errΔ2);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Example != nil) {
        var errΔ3 = g.Example.ToRawInfo().Decode(Ꮡk.of(Schema.ᏑExample)); if (errΔ3 != nil) {
            return (false, errΔ3);
        }
    }

    var errΔ4 = k.Ref.FromGnostic(g.XRef); if (errΔ4 != nil) {
        return (false, errΔ4);
    }
    k.Type = g.Type.GetValue();
    k.Format = Ꮡg.GetFormat();
    k.Title = Ꮡg.GetTitle();

    if (Ꮡg.GetDefault() != nil) {
        var errΔ5 = Ꮡg.GetDefault().ToRawInfo().Decode(Ꮡk.of(Schema.ᏑDefault)); if (errΔ5 != nil) {
            return (false, errΔ5);
        }
    }

    if (g.Maximum != 0.0D) {
        k.Maximum = Ꮡg.ᏑMaximum;
    }

    if (g.Minimum != 0.0D) {
        k.Minimum = Ꮡg.ᏑMinimum;
    }

    k.ExclusiveMaximum = g.ExclusiveMaximum;
    k.ExclusiveMinimum = g.ExclusiveMinimum;

    if (g.MaxLength != 0) {
        k.MaxLength = Ꮡg.ᏑMaxLength;
    }

    if (g.MinLength != 0) {
        k.MinLength = Ꮡg.ᏑMinLength;
    }

    k.Pattern = Ꮡg.GetPattern();

    if (g.MaxItems != 0) {
        k.MaxItems = Ꮡg.ᏑMaxItems;
    }

    if (g.MinItems != 0) {
        k.MinItems = Ꮡg.ᏑMinItems;
    }
    k.UniqueItems = g.UniqueItems;

    if (g.MultipleOf != 0D) {
        k.MultipleOf = Ꮡg.ᏑMultipleOf;
    }

    foreach (var (_, v) in range(Ꮡg.GetEnum())) {
        if (v == nil) {
            continue;
        }

        ref var convert = ref heap<any>(out var Ꮡconvert);
        var errΔ6 = v.ToRawInfo().Decode(Ꮡconvert); if (errΔ6 != nil) {
            return (false, errΔ6);
        }
        k.Enum = append(k.Enum, convert);
    }

    if (g.MaxProperties != 0) {
        k.MaxProperties = Ꮡg.ᏑMaxProperties;
    }

    if (g.MinProperties != 0) {
        k.MinProperties = Ꮡg.ᏑMinProperties;
    }

    k.Required = g.Required;

    if (Ꮡg.GetItems() != nil) {
        k.Items = Ꮡ(new SchemaOrArray());
        foreach (var (_, v) in range(g.Items.GetSchema())) {
            if (v == nil) {
                continue;
            }

            ref var schema = ref heap<Schema>(new Schema(), out var Ꮡschema);
            var (nok, errΔ7) = Ꮡschema.FromGnostic(v); if (errΔ7 != nil) {
                return (false, errΔ7);
            } else if (!nok) {
                ok = false;
            }
            k.Items.Schemas = append(k.Items.Schemas, schema);
        }

        if (len(k.Items.Schemas) == 1) {
            k.Items.Schema = Ꮡ(k.Items.Schemas, 0);
            k.Items.Schemas = default;
        }
    }

    foreach (var (i, v) in range(Ꮡg.GetAllOf())) {
        if (v == nil) {
            continue;
        }

        k.AllOf = append(k.AllOf, new Schema());
        var (nok, errΔ8) = Ꮡ(k.AllOf, i).FromGnostic(v); if (errΔ8 != nil) {
            return (false, errΔ8);
        } else if (!nok) {
            ok = false;
        }
    }

    if (g.Properties != nil) {
        k.Properties = new map<@string, Schema>();
        foreach (var (_, namedSchema) in range(g.Properties.AdditionalProperties)) {
            if (namedSchema == nil) {
                continue;
            }
            var val = Ꮡ(new Schema());
            var (nok, errΔ9) = val.FromGnostic((~namedSchema).Value); if (errΔ9 != nil) {
                return (false, errΔ9);
            } else if (!nok) {
                ok = false;
            }

            k.Properties[namedSchema.Name] = val.Value;
        }
    }

    if (g.AdditionalProperties != nil) {
        k.AdditionalProperties = Ꮡ(new SchemaOrBool());
        if (g.AdditionalProperties.GetSchema() == nil) {
            var evalᴛ1 = g.AdditionalProperties.GetBoolean();
            k.AdditionalProperties.Allows = evalᴛ1;
        } else {
            k.AdditionalProperties.Schema = Ꮡ(new Schema());
            k.AdditionalProperties.Allows = true;

            var evalᴛ2 = g.AdditionalProperties.GetSchema();
            var (nok, errΔ10) = k.AdditionalProperties.Schema.FromGnostic(evalᴛ2); if (errΔ10 != nil) {
                return (false, errΔ10);
            } else if (!nok) {
                ok = false;
            }
        }
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnosticSchemaItem⁔(/*this*/ ж<Schema> Ꮡk, ж<openapi_v2.SchemaItem> Ꮡg) {
    bool ok = default;
    ref var k = ref Ꮡk.DerefOrNull();
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;

    switch (g.Oneof.type()) {
    case ж<openapi_v2.SchemaItem_FileSchema> p: {
        var fileSchema = p.FileSchema;

        var errΔ1 = k.VendorExtensible.FromGnostic(fileSchema.VendorExtension); if (errΔ1 != nil) {
            return (false, errΔ1);
        }

        k.Format = fileSchema.Format;
        k.Title = fileSchema.Title;
        k.Description = fileSchema.Description;
        k.Required = fileSchema.Required;
        k.Type = slice<@string>([fileSchema.Type]);
        k.ReadOnly = fileSchema.ReadOnly;

        if (fileSchema.ExternalDocs != nil) {
            k.ExternalDocs = Ꮡ(new ExternalDocumentation());
            var (nok, errΔ2) = k.ExternalDocs.FromGnostic(fileSchema.ExternalDocs); if (errΔ2 != nil) {
                return (false, errΔ2);
            } else if (!nok) {
                ok = false;
            }
        }

        if (fileSchema.Example != nil) {
            var errΔ3 = fileSchema.Example.ToRawInfo().Decode(Ꮡk.of(Schema.ᏑExample)); if (errΔ3 != nil) {
                return (false, errΔ3);
            }
        }

        if (fileSchema.Default != nil) {
            var errΔ4 = fileSchema.Default.ToRawInfo().Decode(Ꮡk.of(Schema.ᏑDefault)); if (errΔ4 != nil) {
                return (false, errΔ4);
            }
        }
        break;
    }
    case ж<openapi_v2.SchemaItem_Schema> p: {
        var schema = p.Schema;

        {
            var (nok, errΔ5) = Ꮡk.FromGnostic(schema); if (errΔ5 != nil) {
                return (false, errΔ5);
            } else if (!nok) {
                ok = false;
            }
        }
        break;
    }
    default: {
        var p = g.Oneof;
        return (false, errors.New("unrecognized type for SchemaItem"));
    }}

    return (ok, default);
}

internal static error FromGnostic⁔(/*this*/ SecurityDefinitions k, ж<openapi_v2.SecurityDefinitions> g) {
    foreach (var (_, v) in range(g.GetAdditionalProperties())) {
        if (v == nil) {
            continue;
        }
        var secScheme = Ꮡ(new SecurityScheme());
        var err = secScheme.FromGnostic((~v).Value); if (err != nil) {
            return err;
        }
        k[v.Name] = secScheme;
    }

    return default;
}

partial interface GnosticCommonSecurityDefinition {
    @string ΔGetType();
    @string GetDescription();
}

internal partial interface FromGnostic_type /*dyn*/ {
    @string GetName();
}

internal partial interface FromGnostic_typeᴛ1 /*dyn*/ {
    @string GetIn();
}

internal partial interface FromGnostic_typeᴛ2 /*dyn*/ {
    @string GetFlow();
}

internal partial interface FromGnostic_typeᴛ3 /*dyn*/ {
    @string GetAuthorizationUrl();
}

internal partial interface FromGnostic_typeᴛ4 /*dyn*/ {
    @string GetTokenUrl();
}

internal partial interface FromGnostic_typeᴛ5 /*dyn*/ {
    ж<openapi_v2.Oauth2Scopes> GetScopes();
}

internal static error FromGnostic⁔(/*this*/ ref SecuritySchemeProps k, GnosticCommonSecurityDefinition g) {
    k.Type = g.ΔGetType();
    k.Description = g.GetDescription();

    if (g._<FromGnostic_type>(out var hasName)) {
        k.Name = hasName.GetName();
    }

    if (g._<FromGnostic_typeᴛ1>(out var hasIn)) {
        k.In = hasIn.GetIn();
    }

    if (g._<FromGnostic_typeᴛ2>(out var hasFlow)) {
        k.Flow = hasFlow.GetFlow();
    }

    if (g._<FromGnostic_typeᴛ3>(out var hasAuthURL)) {
        k.AuthorizationURL = hasAuthURL.GetAuthorizationUrl();
    }

    if (g._<FromGnostic_typeᴛ4>(out var hasTokenURL)) {
        k.TokenURL = hasTokenURL.GetTokenUrl();
    }

    if (g._<FromGnostic_typeᴛ5>(out var hasScopes)) {
        var scopes = hasScopes.GetScopes();
        if (scopes != nil) {
            k.Scopes = new map<@string, @string>(len(scopes.AdditionalProperties));
            foreach (var (_, v) in range(scopes.AdditionalProperties)) {
                if (v == nil) {
                    continue;
                }

                k.Scopes[v.Name] = v.Value.Value;
            }
        }
    }

    return default;
}

internal static error FromGnostic⁔(/*this*/ ref SecurityScheme k, ж<openapi_v2.SecurityDefinitionsItem> Ꮡg) {
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return default;
    }

    switch (g.Oneof.type()) {
    case ж<openapi_v2.SecurityDefinitionsItem_ApiKeySecurity> s: {
        {
            var err = k.SecuritySchemeProps.FromGnostic(new openapi_v2_ApiKeySecurityжGnosticCommonSecurityDefinition(s.ApiKeySecurity)); if (err != nil) {
                return err;
            }
        }
        {
            var err = k.VendorExtensible.FromGnostic(s.ApiKeySecurity.VendorExtension); if (err != nil) {
                return err;
            }
        }
        return default;
    }
    case ж<openapi_v2.SecurityDefinitionsItem_BasicAuthenticationSecurity> s: {
        {
            var err = k.SecuritySchemeProps.FromGnostic(new openapi_v2_BasicAuthenticationSecurityжGnosticCommonSecurityDefinition(s.BasicAuthenticationSecurity)); if (err != nil) {
                return err;
            }
        }
        {
            var err = k.VendorExtensible.FromGnostic(s.BasicAuthenticationSecurity.VendorExtension); if (err != nil) {
                return err;
            }
        }
        return default;
    }
    case ж<openapi_v2.SecurityDefinitionsItem_Oauth2AccessCodeSecurity> s: {
        {
            var err = k.SecuritySchemeProps.FromGnostic(new openapi_v2_Oauth2AccessCodeSecurityжGnosticCommonSecurityDefinition(s.Oauth2AccessCodeSecurity)); if (err != nil) {
                return err;
            }
        }
        {
            var err = k.VendorExtensible.FromGnostic(s.Oauth2AccessCodeSecurity.VendorExtension); if (err != nil) {
                return err;
            }
        }
        return default;
    }
    case ж<openapi_v2.SecurityDefinitionsItem_Oauth2ApplicationSecurity> s: {
        {
            var err = k.SecuritySchemeProps.FromGnostic(new openapi_v2_Oauth2ApplicationSecurityжGnosticCommonSecurityDefinition(s.Oauth2ApplicationSecurity)); if (err != nil) {
                return err;
            }
        }
        {
            var err = k.VendorExtensible.FromGnostic(s.Oauth2ApplicationSecurity.VendorExtension); if (err != nil) {
                return err;
            }
        }
        return default;
    }
    case ж<openapi_v2.SecurityDefinitionsItem_Oauth2ImplicitSecurity> s: {
        {
            var err = k.SecuritySchemeProps.FromGnostic(new openapi_v2_Oauth2ImplicitSecurityжGnosticCommonSecurityDefinition(s.Oauth2ImplicitSecurity)); if (err != nil) {
                return err;
            }
        }
        {
            var err = k.VendorExtensible.FromGnostic(s.Oauth2ImplicitSecurity.VendorExtension); if (err != nil) {
                return err;
            }
        }
        return default;
    }
    case ж<openapi_v2.SecurityDefinitionsItem_Oauth2PasswordSecurity> s: {
        {
            var err = k.SecuritySchemeProps.FromGnostic(new openapi_v2_Oauth2PasswordSecurityжGnosticCommonSecurityDefinition(s.Oauth2PasswordSecurity)); if (err != nil) {
                return err;
            }
        }
        {
            var err = k.VendorExtensible.FromGnostic(s.Oauth2PasswordSecurity.VendorExtension); if (err != nil) {
                return err;
            }
        }
        return default;
    }
    default: {
        var s = g.Oneof;
        return errors.New("unrecognized SecurityDefinitionsItem");
    }}
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref Tag k, ж<openapi_v2.Tag> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }

    ok = true;

    var (nok, errΔ1) = k.TagProps.FromGnostic(Ꮡg); if (errΔ1 != nil) {
        return (false, errΔ1);
    } else if (!nok) {
        ok = false;
    }

    var errΔ2 = k.VendorExtensible.FromGnostic(g.VendorExtension); if (errΔ2 != nil) {
        return (false, errΔ2);
    }
    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref TagProps k, ж<openapi_v2.Tag> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;
    k.Description = g.Description;
    k.Name = g.Name;

    if (g.ExternalDocs != nil) {
        k.ExternalDocs = Ꮡ(new ExternalDocumentation());
        var (nok, errΔ1) = k.ExternalDocs.FromGnostic(g.ExternalDocs); if (errΔ1 != nil) {
            return (false, errΔ1);
        } else if (!nok) {
            ok = false;
        }
    }

    return (ok, default);
}

internal static (bool ok, error err) FromGnostic⁔(/*this*/ ref ExternalDocumentation k, ж<openapi_v2.ExternalDocs> Ꮡg) {
    bool ok = default;
    ref var g = ref Ꮡg.DerefOrNull();

    if (Ꮡg == nil) {
        return (true, default);
    }
    ok = true;
    k.Description = g.Description;
    k.URL = g.Url;

    if (len(g.VendorExtension) != 0) {
        ok = false;
    }

    return (ok, default);
}

} // end spec_package
