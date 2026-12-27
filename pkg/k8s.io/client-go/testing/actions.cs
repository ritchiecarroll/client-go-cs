/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.client_go;

using fmt = fmt_package;
using path = path_package;
using strings = strings_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class testing_package {

public static GetActionImpl NewRootGetAction(schema.GroupVersionResource resource, @string name) {
    return NewRootGetActionWithOptions(resource, name, new metav1.GetOptions());
}

public static GetActionImpl NewRootGetActionWithOptions(schema.GroupVersionResource resource, @string name, metav1.GetOptions opts) {
    var action = new GetActionImpl();
    action.Verb = "get";
    action.Resource = resource;
    action.Name = name;
    action.GetOptions = opts;

    return action;
}

public static GetActionImpl NewGetAction(schema.GroupVersionResource resource, @string @namespace, @string name) {
    return NewGetActionWithOptions(resource, @namespace, name, new metav1.GetOptions());
}

public static GetActionImpl NewGetActionWithOptions(schema.GroupVersionResource resource, @string @namespace, @string name, metav1.GetOptions opts) {
    var action = new GetActionImpl();
    action.Verb = "get";
    action.Resource = resource;
    action.Namespace = @namespace;
    action.Name = name;
    action.GetOptions = opts;

    return action;
}

public static GetActionImpl NewGetSubresourceAction(schema.GroupVersionResource resource, @string @namespace, @string subresource, @string name) {
    return NewGetSubresourceActionWithOptions(resource, @namespace, subresource, name, new metav1.GetOptions());
}

public static GetActionImpl NewGetSubresourceActionWithOptions(schema.GroupVersionResource resource, @string @namespace, @string subresource, @string name, metav1.GetOptions opts) {
    var action = new GetActionImpl();
    action.Verb = "get";
    action.Resource = resource;
    action.Subresource = subresource;
    action.Namespace = @namespace;
    action.Name = name;
    action.GetOptions = opts;

    return action;
}

public static GetActionImpl NewRootGetSubresourceAction(schema.GroupVersionResource resource, @string subresource, @string name) {
    return NewRootGetSubresourceActionWithOptions(resource, subresource, name, new metav1.GetOptions());
}

public static GetActionImpl NewRootGetSubresourceActionWithOptions(schema.GroupVersionResource resource, @string subresource, @string name, metav1.GetOptions opts) {
    var action = new GetActionImpl();
    action.Verb = "get";
    action.Resource = resource;
    action.Subresource = subresource;
    action.Name = name;
    action.GetOptions = opts;

    return action;
}

public static partial ListActionImpl NewRootListAction(schema.GroupVersionResource resource, schema.GroupVersionKind kind, any opts) {
    var action = new ListActionImpl();
    action.Verb = "list";
    action.Resource = resource;
    action.Kind = kind;
    var (labelSelector, fieldSelector, _) = ExtractFromListOptions(opts);
    action.ListRestrictions = new ListRestrictions(labelSelector, fieldSelector);
    action.ListOptions = new metav1.ListOptions(LabelSelector: labelSelector.String(), FieldSelector: fieldSelector.String());

    return action;
}

public static partial ListActionImpl NewRootListActionWithOptions(schema.GroupVersionResource resource, schema.GroupVersionKind kind, metav1.ListOptions opts) {
    var action = new ListActionImpl();
    action.Verb = "list";
    action.Resource = resource;
    action.Kind = kind;
    action.ListOptions = opts;

    var (labelSelector, fieldSelector, _) = ExtractFromListOptions(opts);
    action.ListRestrictions = new ListRestrictions(labelSelector, fieldSelector);
    action.ListOptions = new metav1.ListOptions(LabelSelector: labelSelector.String(), FieldSelector: fieldSelector.String());

    return action;
}

public static partial ListActionImpl NewListAction(schema.GroupVersionResource resource, schema.GroupVersionKind kind, @string @namespace, any opts) {
    var action = new ListActionImpl();
    action.Verb = "list";
    action.Resource = resource;
    action.Kind = kind;
    action.Namespace = @namespace;
    var (labelSelector, fieldSelector, _) = ExtractFromListOptions(opts);
    action.ListRestrictions = new ListRestrictions(labelSelector, fieldSelector);
    action.ListOptions = new metav1.ListOptions(LabelSelector: labelSelector.String(), FieldSelector: fieldSelector.String());

    return action;
}

public static ListActionImpl NewListActionWithOptions(schema.GroupVersionResource resource, schema.GroupVersionKind kind, @string @namespace, metav1.ListOptions opts) {
    var action = new ListActionImpl();
    action.Verb = "list";
    action.Resource = resource;
    action.Kind = kind;
    action.Namespace = @namespace;
    action.ListOptions = opts;

    var (labelSelector, fieldSelector, _) = ExtractFromListOptions(opts);
    action.ListRestrictions = new ListRestrictions(labelSelector, fieldSelector);

    return action;
}

public static CreateActionImpl NewRootCreateAction(schema.GroupVersionResource resource, runtime.Object @object) {
    return NewRootCreateActionWithOptions(resource, @object, new metav1.CreateOptions());
}

public static CreateActionImpl NewRootCreateActionWithOptions(schema.GroupVersionResource resource, runtime.Object @object, metav1.CreateOptions opts) {
    var action = new CreateActionImpl();
    action.Verb = "create";
    action.Resource = resource;
    action.Object = @object;
    action.CreateOptions = opts;

    return action;
}

public static CreateActionImpl NewCreateAction(schema.GroupVersionResource resource, @string @namespace, runtime.Object @object) {
    return NewCreateActionWithOptions(resource, @namespace, @object, new metav1.CreateOptions());
}

public static CreateActionImpl NewCreateActionWithOptions(schema.GroupVersionResource resource, @string @namespace, runtime.Object @object, metav1.CreateOptions opts) {
    var action = new CreateActionImpl();
    action.Verb = "create";
    action.Resource = resource;
    action.Namespace = @namespace;
    action.Object = @object;
    action.CreateOptions = opts;

    return action;
}

public static CreateActionImpl NewRootCreateSubresourceAction(schema.GroupVersionResource resource, @string name, @string subresource, runtime.Object @object) {
    return NewRootCreateSubresourceActionWithOptions(resource, name, subresource, @object, new metav1.CreateOptions());
}

public static CreateActionImpl NewRootCreateSubresourceActionWithOptions(schema.GroupVersionResource resource, @string name, @string subresource, runtime.Object @object, metav1.CreateOptions opts) {
    var action = new CreateActionImpl();
    action.Verb = "create";
    action.Resource = resource;
    action.Subresource = subresource;
    action.Name = name;
    action.Object = @object;
    action.CreateOptions = opts;

    return action;
}

public static CreateActionImpl NewCreateSubresourceAction(schema.GroupVersionResource resource, @string name, @string subresource, @string @namespace, runtime.Object @object) {
    return NewCreateSubresourceActionWithOptions(resource, name, subresource, @namespace, @object, new metav1.CreateOptions());
}

public static CreateActionImpl NewCreateSubresourceActionWithOptions(schema.GroupVersionResource resource, @string name, @string subresource, @string @namespace, runtime.Object @object, metav1.CreateOptions opts) {
    var action = new CreateActionImpl();
    action.Verb = "create";
    action.Resource = resource;
    action.Namespace = @namespace;
    action.Subresource = subresource;
    action.Name = name;
    action.Object = @object;
    action.CreateOptions = opts;

    return action;
}

public static UpdateActionImpl NewRootUpdateAction(schema.GroupVersionResource resource, runtime.Object @object) {
    return NewRootUpdateActionWithOptions(resource, @object, new metav1.UpdateOptions());
}

public static UpdateActionImpl NewRootUpdateActionWithOptions(schema.GroupVersionResource resource, runtime.Object @object, metav1.UpdateOptions opts) {
    var action = new UpdateActionImpl();
    action.Verb = "update";
    action.Resource = resource;
    action.Object = @object;
    action.UpdateOptions = opts;

    return action;
}

public static UpdateActionImpl NewUpdateAction(schema.GroupVersionResource resource, @string @namespace, runtime.Object @object) {
    return NewUpdateActionWithOptions(resource, @namespace, @object, new metav1.UpdateOptions());
}

public static UpdateActionImpl NewUpdateActionWithOptions(schema.GroupVersionResource resource, @string @namespace, runtime.Object @object, metav1.UpdateOptions opts) {
    var action = new UpdateActionImpl();
    action.Verb = "update";
    action.Resource = resource;
    action.Namespace = @namespace;
    action.Object = @object;
    action.UpdateOptions = opts;

    return action;
}

public static PatchActionImpl NewRootPatchAction(schema.GroupVersionResource resource, @string name, types.PatchType pt, slice<byte> patch) {
    return NewRootPatchActionWithOptions(resource, name, pt, patch, new metav1.PatchOptions());
}

public static PatchActionImpl NewRootPatchActionWithOptions(schema.GroupVersionResource resource, @string name, types.PatchType pt, slice<byte> patch, metav1.PatchOptions opts) {
    var action = new PatchActionImpl();
    action.Verb = "patch";
    action.Resource = resource;
    action.Name = name;
    action.PatchType = pt;
    action.Patch = patch;
    action.PatchOptions = opts;

    return action;
}

public static PatchActionImpl NewPatchAction(schema.GroupVersionResource resource, @string @namespace, @string name, types.PatchType pt, slice<byte> patch) {
    return NewPatchActionWithOptions(resource, @namespace, name, pt, patch, new metav1.PatchOptions());
}

public static PatchActionImpl NewPatchActionWithOptions(schema.GroupVersionResource resource, @string @namespace, @string name, types.PatchType pt, slice<byte> patch, metav1.PatchOptions opts) {
    var action = new PatchActionImpl();
    action.Verb = "patch";
    action.Resource = resource;
    action.Namespace = @namespace;
    action.Name = name;
    action.PatchType = pt;
    action.Patch = patch;
    action.PatchOptions = opts;

    return action;
}

public static PatchActionImpl NewRootPatchSubresourceAction(schema.GroupVersionResource resource, @string name, types.PatchType pt, slice<byte> patch, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp;

    return NewRootPatchSubresourceActionWithOptions(resource, name, pt, patch, new metav1.PatchOptions(), subresources.ꓸꓸꓸ);
}

public static PatchActionImpl NewRootPatchSubresourceActionWithOptions(schema.GroupVersionResource resource, @string name, types.PatchType pt, slice<byte> patch, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp;

    var action = new PatchActionImpl();
    action.Verb = "patch";
    action.Resource = resource;
    action.Subresource = path.Join(subresources.ꓸꓸꓸ);
    action.Name = name;
    action.PatchType = pt;
    action.Patch = patch;
    action.PatchOptions = opts;

    return action;
}

public static PatchActionImpl NewPatchSubresourceAction(schema.GroupVersionResource resource, @string @namespace, @string name, types.PatchType pt, slice<byte> patch, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp;

    return NewPatchSubresourceActionWithOptions(resource, @namespace, name, pt, patch, new metav1.PatchOptions(), subresources.ꓸꓸꓸ);
}

public static PatchActionImpl NewPatchSubresourceActionWithOptions(schema.GroupVersionResource resource, @string @namespace, @string name, types.PatchType pt, slice<byte> patch, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp;

    var action = new PatchActionImpl();
    action.Verb = "patch";
    action.Resource = resource;
    action.Subresource = path.Join(subresources.ꓸꓸꓸ);
    action.Namespace = @namespace;
    action.Name = name;
    action.PatchType = pt;
    action.Patch = patch;
    action.PatchOptions = opts;

    return action;
}

public static UpdateActionImpl NewRootUpdateSubresourceAction(schema.GroupVersionResource resource, @string subresource, runtime.Object @object) {
    return NewRootUpdateSubresourceActionWithOptions(resource, subresource, @object, new metav1.UpdateOptions());
}

public static UpdateActionImpl NewRootUpdateSubresourceActionWithOptions(schema.GroupVersionResource resource, @string subresource, runtime.Object @object, metav1.UpdateOptions opts) {
    var action = new UpdateActionImpl();
    action.Verb = "update";
    action.Resource = resource;
    action.Subresource = subresource;
    action.Object = @object;
    action.UpdateOptions = opts;

    return action;
}

public static UpdateActionImpl NewUpdateSubresourceAction(schema.GroupVersionResource resource, @string subresource, @string @namespace, runtime.Object @object) {
    return NewUpdateSubresourceActionWithOptions(resource, subresource, @namespace, @object, new metav1.UpdateOptions());
}

public static UpdateActionImpl NewUpdateSubresourceActionWithOptions(schema.GroupVersionResource resource, @string subresource, @string @namespace, runtime.Object @object, metav1.UpdateOptions opts) {
    var action = new UpdateActionImpl();
    action.Verb = "update";
    action.Resource = resource;
    action.Subresource = subresource;
    action.Namespace = @namespace;
    action.Object = @object;
    action.UpdateOptions = opts;

    return action;
}

public static DeleteActionImpl NewRootDeleteAction(schema.GroupVersionResource resource, @string name) {
    return NewRootDeleteActionWithOptions(resource, name, new metav1.DeleteOptions());
}

public static DeleteActionImpl NewRootDeleteActionWithOptions(schema.GroupVersionResource resource, @string name, metav1.DeleteOptions opts) {
    var action = new DeleteActionImpl();
    action.Verb = "delete";
    action.Resource = resource;
    action.Name = name;
    action.DeleteOptions = opts;

    return action;
}

public static DeleteActionImpl NewRootDeleteSubresourceAction(schema.GroupVersionResource resource, @string subresource, @string name) {
    return NewRootDeleteSubresourceActionWithOptions(resource, subresource, name, new metav1.DeleteOptions());
}

public static DeleteActionImpl NewRootDeleteSubresourceActionWithOptions(schema.GroupVersionResource resource, @string subresource, @string name, metav1.DeleteOptions opts) {
    var action = new DeleteActionImpl();
    action.Verb = "delete";
    action.Resource = resource;
    action.Subresource = subresource;
    action.Name = name;
    action.DeleteOptions = opts;

    return action;
}

public static DeleteActionImpl NewDeleteAction(schema.GroupVersionResource resource, @string @namespace, @string name) {
    return NewDeleteActionWithOptions(resource, @namespace, name, new metav1.DeleteOptions());
}

public static DeleteActionImpl NewDeleteActionWithOptions(schema.GroupVersionResource resource, @string @namespace, @string name, metav1.DeleteOptions opts) {
    var action = new DeleteActionImpl();
    action.Verb = "delete";
    action.Resource = resource;
    action.Namespace = @namespace;
    action.Name = name;
    action.DeleteOptions = opts;

    return action;
}

public static DeleteActionImpl NewDeleteSubresourceAction(schema.GroupVersionResource resource, @string subresource, @string @namespace, @string name) {
    return NewDeleteSubresourceActionWithOptions(resource, subresource, @namespace, name, new metav1.DeleteOptions());
}

public static DeleteActionImpl NewDeleteSubresourceActionWithOptions(schema.GroupVersionResource resource, @string subresource, @string @namespace, @string name, metav1.DeleteOptions opts) {
    var action = new DeleteActionImpl();
    action.Verb = "delete";
    action.Resource = resource;
    action.Subresource = subresource;
    action.Namespace = @namespace;
    action.Name = name;
    action.DeleteOptions = opts;

    return action;
}

public static DeleteCollectionActionImpl NewRootDeleteCollectionAction(schema.GroupVersionResource resource, any opts) {
    var (listOpts, _) = opts._<metav1.ListOptions>(ᐧ);
    return NewRootDeleteCollectionActionWithOptions(resource, new metav1.DeleteOptions(), listOpts);
}

public static DeleteCollectionActionImpl NewRootDeleteCollectionActionWithOptions(schema.GroupVersionResource resource, metav1.DeleteOptions deleteOpts, metav1.ListOptions listOpts) {
    var action = new DeleteCollectionActionImpl();
    action.Verb = "delete-collection";
    action.Resource = resource;
    action.DeleteOptions = deleteOpts;
    action.ListOptions = listOpts;

    var (labelSelector, fieldSelector, _) = ExtractFromListOptions(listOpts);
    action.ListRestrictions = new ListRestrictions(labelSelector, fieldSelector);

    return action;
}

public static DeleteCollectionActionImpl NewDeleteCollectionAction(schema.GroupVersionResource resource, @string @namespace, any opts) {
    var (listOpts, _) = opts._<metav1.ListOptions>(ᐧ);
    return NewDeleteCollectionActionWithOptions(resource, @namespace, new metav1.DeleteOptions(), listOpts);
}

public static DeleteCollectionActionImpl NewDeleteCollectionActionWithOptions(schema.GroupVersionResource resource, @string @namespace, metav1.DeleteOptions deleteOpts, metav1.ListOptions listOpts) {
    var action = new DeleteCollectionActionImpl();
    action.Verb = "delete-collection";
    action.Resource = resource;
    action.Namespace = @namespace;
    action.DeleteOptions = deleteOpts;
    action.ListOptions = listOpts;

    var (labelSelector, fieldSelector, _) = ExtractFromListOptions(listOpts);
    action.ListRestrictions = new ListRestrictions(labelSelector, fieldSelector);

    return action;
}

public static WatchActionImpl NewRootWatchAction(schema.GroupVersionResource resource, any opts) {
    var (listOpts, _) = opts._<metav1.ListOptions>(ᐧ);
    return NewRootWatchActionWithOptions(resource, listOpts);
}

public static WatchActionImpl NewRootWatchActionWithOptions(schema.GroupVersionResource resource, metav1.ListOptions opts) {
    var action = new WatchActionImpl();
    action.Verb = "watch";
    action.Resource = resource;
    action.ListOptions = opts;

    var (labelSelector, fieldSelector, resourceVersion) = ExtractFromListOptions(opts);
    action.WatchRestrictions = new WatchRestrictions(labelSelector, fieldSelector, resourceVersion);

    return action;
}

public static (labels.Selector labelSelector, fields.Selector fieldSelector, @string resourceVersion) ExtractFromListOptions(any opts) {
    labels.Selector labelSelector = default;
    fields.Selector fieldSelector = default;
    @string resourceVersion = default;

    error err = default;
    switch (opts.type()) {
    case metav1.ListOptions t: {
        (labelSelector, err) = labels.Parse(t.LabelSelector);
        if (err != nil) {
            throw panic(fmt.Errorf("invalid selector %q: %v"u8, t.LabelSelector, err));
        }
        (fieldSelector, err) = fields.ParseSelector(t.FieldSelector);
        if (err != nil) {
            throw panic(fmt.Errorf("invalid selector %q: %v"u8, t.FieldSelector, err));
        }
        resourceVersion = t.ResourceVersion;
        break;
    }
    default: {
        var t = opts;
        throw panic(fmt.Errorf("expect a ListOptions %T"u8, opts));
        break;
    }}
    if (labelSelector == nil) {
        labelSelector = labels.Everything();
    }
    if (fieldSelector == nil) {
        fieldSelector = fields.Everything();
    }
    return (labelSelector, fieldSelector, resourceVersion);
}

public static WatchActionImpl NewWatchAction(schema.GroupVersionResource resource, @string @namespace, any opts) {
    var (listOpts, _) = opts._<metav1.ListOptions>(ᐧ);
    return NewWatchActionWithOptions(resource, @namespace, listOpts);
}

public static WatchActionImpl NewWatchActionWithOptions(schema.GroupVersionResource resource, @string @namespace, metav1.ListOptions opts) {
    var action = new WatchActionImpl();
    action.Verb = "watch";
    action.Resource = resource;
    action.Namespace = @namespace;
    action.ListOptions = opts;

    var (labelSelector, fieldSelector, resourceVersion) = ExtractFromListOptions(opts);
    action.WatchRestrictions = new WatchRestrictions(labelSelector, fieldSelector, resourceVersion);

    return action;
}

public static ProxyGetActionImpl NewProxyGetAction(schema.GroupVersionResource resource, @string @namespace, @string scheme, @string name, @string port, @string path, map<@string, @string> @params) {
    var action = new ProxyGetActionImpl();
    action.Verb = "get";
    action.Resource = resource;
    action.Namespace = @namespace;
    action.Scheme = scheme;
    action.Name = name;
    action.Port = port;
    action.Path = path;
    action.Params = @params;
    return action;
}

partial struct ListRestrictions {
    public labels.Selector Labels;
    public fields.Selector Fields;
}
partial struct WatchRestrictions {
    public labels.Selector Labels;
    public fields.Selector Fields;
    public @string ResourceVersion;
}

partial interface Action {
    @string GetNamespace();
    @string GetVerb();
    schema.GroupVersionResource GetResource();
    @string GetSubresource();
    bool Matches(@string verb, @string resource);
    Action DeepCopy();
}

partial interface GenericAction :
    Action
{
    any GetValue();
}

partial interface GetAction :
    Action
{
    @string GetName();
}

partial interface ListAction :
    Action
{
    ListRestrictions GetListRestrictions();
}

partial interface CreateAction :
    Action
{
    runtime.Object GetObject();
}

partial interface UpdateAction :
    Action
{
    runtime.Object GetObject();
}

partial interface DeleteAction :
    Action
{
    @string GetName();
    metav1.DeleteOptions GetDeleteOptions();
}

partial interface DeleteCollectionAction :
    Action
{
    ListRestrictions GetListRestrictions();
}

partial interface PatchAction :
    Action
{
    @string GetName();
    types.PatchType GetPatchType();
    slice<byte> GetPatch();
}

partial interface WatchAction :
    Action
{
    WatchRestrictions GetWatchRestrictions();
}

partial interface ProxyGetAction :
    Action
{
    @string GetScheme();
    @string GetName();
    @string GetPort();
    @string GetPath();
    map<@string, @string> GetParams();
}

partial struct ActionImpl {
    public @string Namespace;
    public @string Verb;
    public schema.GroupVersionResource Resource;
    public @string Subresource;
}

internal static @string GetNamespace⁔(/*this*/ ActionImpl a) {
    return a.Namespace;
}
internal static @string GetVerb⁔(/*this*/ ActionImpl a) {
    return a.Verb;
}
internal static schema.GroupVersionResource GetResource⁔(/*this*/ ActionImpl a) {
    return a.Resource;
}
internal static @string GetSubresource⁔(/*this*/ ActionImpl a) {
    return a.Subresource;
}
internal static bool Matches⁔(/*this*/ ActionImpl a, @string verb, @string resource) {
    if (!strings.Contains(resource, "/")) {
        return strings.EqualFold(verb, a.Verb) && strings.EqualFold(resource, a.Resource.Resource);
    }

    var parts = strings.SplitN(resource, "/", 2);
    @string topresource = parts[0];
    @string subresource = parts[1];

    return strings.EqualFold(verb, a.Verb) && strings.EqualFold(topresource, a.Resource.Resource) && strings.EqualFold(subresource, a.Subresource);
}
internal static Action DeepCopy⁔(/*this*/ ActionImpl a) {
    var ret = a;
    return ret;
}

partial struct GenericActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public any Value;
}

internal static any GetValue⁔(/*this*/ GenericActionImpl a) {
    return a.Value;
}

internal static Action DeepCopy⁔(/*this*/ GenericActionImpl a) {
    return new GenericActionImpl(
        ActionImpl: a.ActionImpl.DeepCopy()._<ActionImpl>(),
        Value: a.Value
    );
}

partial struct GetActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public @string Name;
    public metav1.GetOptions GetOptions;
}

internal static @string GetName⁔(/*this*/ GetActionImpl a) {
    return a.Name;
}

internal static metav1.GetOptions GetGetOptions⁔(/*this*/ GetActionImpl a) {
    return a.GetOptions;
}

internal static Action DeepCopy⁔(/*this*/ GetActionImpl aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    var evalᴛ1 = a.ActionImpl.DeepCopy();
    var evalᴛ2 = evalᴛ1._<ActionImpl>();
    var evalᴛ3 = Ꮡa.ᏑGetOptions.DeepCopy();
    return new GetActionImpl(
        ActionImpl: evalᴛ2,
        Name: a.Name,
        GetOptions: evalᴛ3.Value
    );
}

partial struct ListActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public schema.GroupVersionKind Kind;
    public @string Name;
    public ListRestrictions ListRestrictions;
    public metav1.ListOptions ListOptions;
}

internal static schema.GroupVersionKind GetKind⁔(/*this*/ ListActionImpl a) {
    return a.Kind;
}

internal static ListRestrictions GetListRestrictions⁔(/*this*/ ListActionImpl a) {
    return a.ListRestrictions;
}

internal static metav1.ListOptions GetListOptions⁔(/*this*/ ListActionImpl a) {
    return a.ListOptions;
}

internal static partial Action DeepCopy⁔(/*this*/ ListActionImpl aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    var evalᴛ1 = a.ActionImpl.DeepCopy();
    var evalᴛ2 = evalᴛ1._<ActionImpl>();
    var evalᴛ3 = a.ListRestrictions.Labels.DeepCopySelector();
    var evalᴛ4 = a.ListRestrictions.Fields.DeepCopySelector();
    var evalᴛ5 = Ꮡa.ᏑListOptions.DeepCopy();
    return new ListActionImpl(
        ActionImpl: evalᴛ2,
        Kind: a.Kind,
        Name: a.Name,
        ListRestrictions: new ListRestrictions(
            Labels: evalᴛ3,
            Fields: evalᴛ4
        ),
        ListOptions: evalᴛ5.Value
    );
}

partial struct CreateActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public @string Name;
    public runtime.Object Object;
    public metav1.CreateOptions CreateOptions;
}

internal static runtime.Object GetObject⁔(/*this*/ CreateActionImpl a) {
    return a.Object;
}

internal static metav1.CreateOptions GetCreateOptions⁔(/*this*/ CreateActionImpl a) {
    return a.CreateOptions;
}

internal static partial Action DeepCopy⁔(/*this*/ CreateActionImpl aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    var evalᴛ1 = a.ActionImpl.DeepCopy();
    var evalᴛ2 = evalᴛ1._<ActionImpl>();
    var evalᴛ3 = a.Object.DeepCopyObject();
    var evalᴛ4 = Ꮡa.ᏑCreateOptions.DeepCopy();
    return new CreateActionImpl(
        ActionImpl: evalᴛ2,
        Name: a.Name,
        Object: evalᴛ3,
        CreateOptions: evalᴛ4.Value
    );
}

partial struct UpdateActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public runtime.Object Object;
    public metav1.UpdateOptions UpdateOptions;
}

internal static runtime.Object GetObject⁔(/*this*/ UpdateActionImpl a) {
    return a.Object;
}

internal static metav1.UpdateOptions GetUpdateOptions⁔(/*this*/ UpdateActionImpl a) {
    return a.UpdateOptions;
}

internal static partial Action DeepCopy⁔(/*this*/ UpdateActionImpl aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    return new UpdateActionImpl(
        ActionImpl: a.ActionImpl.DeepCopy()._<ActionImpl>(),
        Object: a.Object.DeepCopyObject(),
        UpdateOptions: Ꮡa.ᏑUpdateOptions.DeepCopy().Value
    );
}

partial struct PatchActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public @string Name;
    public types.PatchType PatchType;
    public slice<byte> Patch;
    public metav1.PatchOptions PatchOptions;
}

internal static @string GetName⁔(/*this*/ PatchActionImpl a) {
    return a.Name;
}

internal static slice<byte> GetPatch⁔(/*this*/ PatchActionImpl a) {
    return a.Patch;
}

internal static types.PatchType GetPatchType⁔(/*this*/ PatchActionImpl a) {
    return a.PatchType;
}

internal static metav1.PatchOptions GetPatchOptions⁔(/*this*/ PatchActionImpl a) {
    return a.PatchOptions;
}

internal static Action DeepCopy⁔(/*this*/ PatchActionImpl aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    var patch = new slice<byte>(len(a.Patch));
    copy(patch, a.Patch);
    var evalᴛ1 = a.ActionImpl.DeepCopy();
    var evalᴛ2 = evalᴛ1._<ActionImpl>();
    var evalᴛ3 = Ꮡa.ᏑPatchOptions.DeepCopy();
    return new PatchActionImpl(
        ActionImpl: evalᴛ2,
        Name: a.Name,
        PatchType: a.PatchType,
        Patch: patch,
        PatchOptions: evalᴛ3.Value
    );
}

partial struct DeleteActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public @string Name;
    public metav1.DeleteOptions DeleteOptions;
}

internal static @string GetName⁔(/*this*/ DeleteActionImpl a) {
    return a.Name;
}

internal static metav1.DeleteOptions GetDeleteOptions⁔(/*this*/ DeleteActionImpl a) {
    return a.DeleteOptions;
}

internal static Action DeepCopy⁔(/*this*/ DeleteActionImpl aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    var evalᴛ1 = a.ActionImpl.DeepCopy();
    var evalᴛ2 = evalᴛ1._<ActionImpl>();
    var evalᴛ3 = Ꮡa.ᏑDeleteOptions.DeepCopy();
    return new DeleteActionImpl(
        ActionImpl: evalᴛ2,
        Name: a.Name,
        DeleteOptions: evalᴛ3.Value
    );
}

partial struct DeleteCollectionActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public ListRestrictions ListRestrictions;
    public metav1.DeleteOptions DeleteOptions;
    public metav1.ListOptions ListOptions;
}

internal static ListRestrictions GetListRestrictions⁔(/*this*/ DeleteCollectionActionImpl a) {
    return a.ListRestrictions;
}

internal static metav1.DeleteOptions GetDeleteOptions⁔(/*this*/ DeleteCollectionActionImpl a) {
    return a.DeleteOptions;
}

internal static metav1.ListOptions GetListOptions⁔(/*this*/ DeleteCollectionActionImpl a) {
    return a.ListOptions;
}

internal static partial Action DeepCopy⁔(/*this*/ DeleteCollectionActionImpl aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    var evalᴛ1 = a.ActionImpl.DeepCopy();
    var evalᴛ2 = evalᴛ1._<ActionImpl>();
    var evalᴛ3 = a.ListRestrictions.Labels.DeepCopySelector();
    var evalᴛ4 = a.ListRestrictions.Fields.DeepCopySelector();
    var evalᴛ5 = Ꮡa.ᏑDeleteOptions.DeepCopy();
    var evalᴛ6 = Ꮡa.ᏑListOptions.DeepCopy();
    return new DeleteCollectionActionImpl(
        ActionImpl: evalᴛ2,
        ListRestrictions: new ListRestrictions(
            Labels: evalᴛ3,
            Fields: evalᴛ4
        ),
        DeleteOptions: evalᴛ5.Value,
        ListOptions: evalᴛ6.Value
    );
}

partial struct WatchActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public WatchRestrictions WatchRestrictions;
    public metav1.ListOptions ListOptions;
}

internal static WatchRestrictions GetWatchRestrictions⁔(/*this*/ WatchActionImpl a) {
    return a.WatchRestrictions;
}

internal static metav1.ListOptions GetListOptions⁔(/*this*/ WatchActionImpl a) {
    return a.ListOptions;
}

internal static partial Action DeepCopy⁔(/*this*/ WatchActionImpl aʗp) {
    ref var a = ref heap(aʗp, out var Ꮡa);

    var evalᴛ1 = a.ActionImpl.DeepCopy();
    var evalᴛ2 = evalᴛ1._<ActionImpl>();
    var evalᴛ3 = a.WatchRestrictions.Labels.DeepCopySelector();
    var evalᴛ4 = a.WatchRestrictions.Fields.DeepCopySelector();
    var evalᴛ5 = Ꮡa.ᏑListOptions.DeepCopy();
    return new WatchActionImpl(
        ActionImpl: evalᴛ2,
        WatchRestrictions: new WatchRestrictions(
            Labels: evalᴛ3,
            Fields: evalᴛ4,
            ResourceVersion: a.WatchRestrictions.ResourceVersion
        ),
        ListOptions: evalᴛ5.Value
    );
}

partial struct ProxyGetActionImpl {
    /*embed*/ public ActionImpl ActionImpl;
    public @string Scheme;
    public @string Name;
    public @string Port;
    public @string Path;
    public map<@string, @string> Params;
}

internal static @string GetScheme⁔(/*this*/ ProxyGetActionImpl a) {
    return a.Scheme;
}

internal static @string GetName⁔(/*this*/ ProxyGetActionImpl a) {
    return a.Name;
}

internal static @string GetPort⁔(/*this*/ ProxyGetActionImpl a) {
    return a.Port;
}

internal static @string GetPath⁔(/*this*/ ProxyGetActionImpl a) {
    return a.Path;
}

internal static map<@string, @string> GetParams⁔(/*this*/ ProxyGetActionImpl a) {
    return a.Params;
}

internal static Action DeepCopy⁔(/*this*/ ProxyGetActionImpl a) {
    var @params = new map<@string, @string>{};
    foreach (var (k, v) in a.Params) {
        @params[k] = v;
    }
    return new ProxyGetActionImpl(
        ActionImpl: a.ActionImpl.DeepCopy()._<ActionImpl>(),
        Scheme: a.Scheme,
        Name: a.Name,
        Port: a.Port,
        Path: a.Path,
        Params: @params
    );
}

} // end testing_package
