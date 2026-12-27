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

namespace go.k8s.io.client_go.applyconfigurations.events;

using eventsv1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1beta1_package {

partial struct EventApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<metav1.MicroTime> EventTime; /*`json:"eventTime,omitempty"`*/
    public ж<EventSeriesApplyConfiguration> Series; /*`json:"series,omitempty"`*/
    public ж<@string> ReportingController; /*`json:"reportingController,omitempty"`*/
    public ж<@string> ReportingInstance; /*`json:"reportingInstance,omitempty"`*/
    public ж<@string> Action; /*`json:"action,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<corev1.ObjectReferenceApplyConfiguration> Regarding; /*`json:"regarding,omitempty"`*/
    public ж<corev1.ObjectReferenceApplyConfiguration> Related; /*`json:"related,omitempty"`*/
    public ж<@string> Note; /*`json:"note,omitempty"`*/
    public ж<@string> Type; /*`json:"type,omitempty"`*/
    public ж<corev1.EventSourceApplyConfiguration> DeprecatedSource; /*`json:"deprecatedSource,omitempty"`*/
    public ж<metav1.Time> DeprecatedFirstTimestamp; /*`json:"deprecatedFirstTimestamp,omitempty"`*/
    public ж<metav1.Time> DeprecatedLastTimestamp; /*`json:"deprecatedLastTimestamp,omitempty"`*/
    public ж<int32> DeprecatedCount; /*`json:"deprecatedCount,omitempty"`*/
}

public static ж<EventApplyConfiguration> Event(@string name, @string @namespace) {
    var b = Ꮡ(new EventApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("Event");
    b.WithAPIVersion("events.k8s.io/v1beta1");
    return b;
}

public static (ж<EventApplyConfiguration>, error) ExtractEventFrom(ж<eventsv1beta1.Event> Ꮡevent, @string fieldManager, @string subresource) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    var b = Ꮡ(new EventApplyConfiguration());
    var err = managedfields.ExtractInto(new eventsv1beta1.EventжObject(Ꮡevent), @internal.Parser().Type("io.k8s.api.events.v1beta1.Event"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(@event.Name);
    b.WithNamespace(@event.Namespace);

    b.WithKind("Event");
    b.WithAPIVersion("events.k8s.io/v1beta1");
    return (b, default);
}

public static (ж<EventApplyConfiguration>, error) ExtractEvent(ж<eventsv1beta1.Event> @event, @string fieldManager) {
    return ExtractEventFrom(@event, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ EventApplyConfiguration b) { }

internal static ж<EventApplyConfiguration> WithKind⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithName⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithGenerateName⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithNamespace⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithUID⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithGeneration⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithLabels⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<EventApplyConfiguration> WithAnnotations⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<EventApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<EventApplyConfiguration> WithFinalizers⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref EventApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<EventApplyConfiguration> WithEventTime⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, metav1.MicroTime valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EventTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithSeries⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, ж<EventSeriesApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Series = value;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithReportingController⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReportingController = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithReportingInstance⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReportingInstance = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithAction⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Action = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithReason⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithRegarding⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, ж<corev1.ObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Regarding = value;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithRelated⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, ж<corev1.ObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Related = value;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithNote⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Note = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithType⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithDeprecatedSource⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, ж<corev1.EventSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DeprecatedSource = value;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithDeprecatedFirstTimestamp⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DeprecatedFirstTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithDeprecatedLastTimestamp⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DeprecatedLastTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EventApplyConfiguration> WithDeprecatedCount⁔(/*this*/ ж<EventApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DeprecatedCount = Ꮡvalue;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref EventApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref EventApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref EventApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref EventApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta1_package
