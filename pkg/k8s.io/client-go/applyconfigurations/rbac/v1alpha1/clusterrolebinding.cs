/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.client_go.applyconfigurations.rbac;

using rbacv1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжSubjectApplyConfiguration = variadic<ж<v1alpha1_package.SubjectApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1alpha1_package {

partial struct ClusterRoleBindingApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public slice<SubjectApplyConfiguration> Subjects; /*`json:"subjects,omitempty"`*/
    public ж<RoleRefApplyConfiguration> RoleRef; /*`json:"roleRef,omitempty"`*/
}

public static ж<ClusterRoleBindingApplyConfiguration> ClusterRoleBinding(@string name) {
    var b = Ꮡ(new ClusterRoleBindingApplyConfiguration());
    b.WithName(name);
    b.WithKind("ClusterRoleBinding");
    b.WithAPIVersion("rbac.authorization.k8s.io/v1alpha1");
    return b;
}

public static (ж<ClusterRoleBindingApplyConfiguration>, error) ExtractClusterRoleBindingFrom(ж<rbacv1alpha1.ClusterRoleBinding> ᏑclusterRoleBinding, @string fieldManager, @string subresource) {
    ref var clusterRoleBinding = ref ᏑclusterRoleBinding.DerefOrNull();

    var b = Ꮡ(new ClusterRoleBindingApplyConfiguration());
    var err = managedfields.ExtractInto(new rbacv1alpha1.ClusterRoleBindingжObject(ᏑclusterRoleBinding), @internal.Parser().Type("io.k8s.api.rbac.v1alpha1.ClusterRoleBinding"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(clusterRoleBinding.Name);

    b.WithKind("ClusterRoleBinding");
    b.WithAPIVersion("rbac.authorization.k8s.io/v1alpha1");
    return (b, default);
}

public static (ж<ClusterRoleBindingApplyConfiguration>, error) ExtractClusterRoleBinding(ж<rbacv1alpha1.ClusterRoleBinding> clusterRoleBinding, @string fieldManager) {
    return ExtractClusterRoleBindingFrom(clusterRoleBinding, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ ClusterRoleBindingApplyConfiguration b) { }

internal static ж<ClusterRoleBindingApplyConfiguration> WithKind⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithName⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithGenerateName⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithNamespace⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithUID⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithGeneration⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithLabels⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    if (b.ObjectMetaApplyConfiguration.Labels == nil && len(entries) > 0) {
        b.ObjectMetaApplyConfiguration.Labels = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.ObjectMetaApplyConfiguration.Labels[k] = v;
    }
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithAnnotations⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    if (b.ObjectMetaApplyConfiguration.Annotations == nil && len(entries) > 0) {
        b.ObjectMetaApplyConfiguration.Annotations = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.ObjectMetaApplyConfiguration.Annotations[k] = v;
    }
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithOwnerReferences");
        }
        b.ObjectMetaApplyConfiguration.OwnerReferences = append(b.ObjectMetaApplyConfiguration.OwnerReferences, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithFinalizers⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref ClusterRoleBindingApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithSubjects⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸжSubjectApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithSubjects");
        }
        b.Subjects = append(b.Subjects, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ClusterRoleBindingApplyConfiguration> WithRoleRef⁔(/*this*/ ж<ClusterRoleBindingApplyConfiguration> Ꮡb, ж<RoleRefApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.RoleRef = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref ClusterRoleBindingApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref ClusterRoleBindingApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref ClusterRoleBindingApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref ClusterRoleBindingApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1alpha1_package
