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

namespace go.k8s.io.client_go.applyconfigurations.core;

partial class v1_package {

partial struct ProbeApplyConfiguration {
    /*embed*/ public ProbeHandlerApplyConfiguration ProbeHandlerApplyConfiguration; /*`json:""`*/
    public ж<int32> InitialDelaySeconds; /*`json:"initialDelaySeconds,omitempty"`*/
    public ж<int32> TimeoutSeconds; /*`json:"timeoutSeconds,omitempty"`*/
    public ж<int32> PeriodSeconds; /*`json:"periodSeconds,omitempty"`*/
    public ж<int32> SuccessThreshold; /*`json:"successThreshold,omitempty"`*/
    public ж<int32> FailureThreshold; /*`json:"failureThreshold,omitempty"`*/
    public ж<int64> TerminationGracePeriodSeconds; /*`json:"terminationGracePeriodSeconds,omitempty"`*/
}

public static ж<ProbeApplyConfiguration> Probe() {
    return Ꮡ(new ProbeApplyConfiguration());
}

internal static ж<ProbeApplyConfiguration> WithExec⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, ж<ExecActionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ProbeHandlerApplyConfiguration.Exec = value;
    return Ꮡb;
}

internal static ж<ProbeApplyConfiguration> WithHTTPGet⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, ж<HTTPGetActionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ProbeHandlerApplyConfiguration.HTTPGet = value;
    return Ꮡb;
}

internal static ж<ProbeApplyConfiguration> WithTCPSocket⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, ж<TCPSocketActionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ProbeHandlerApplyConfiguration.TCPSocket = value;
    return Ꮡb;
}

internal static ж<ProbeApplyConfiguration> WithGRPC⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, ж<GRPCActionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ProbeHandlerApplyConfiguration.GRPC = value;
    return Ꮡb;
}

internal static ж<ProbeApplyConfiguration> WithInitialDelaySeconds⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.InitialDelaySeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ProbeApplyConfiguration> WithTimeoutSeconds⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TimeoutSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ProbeApplyConfiguration> WithPeriodSeconds⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ProbeApplyConfiguration> WithSuccessThreshold⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SuccessThreshold = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ProbeApplyConfiguration> WithFailureThreshold⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FailureThreshold = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ProbeApplyConfiguration> WithTerminationGracePeriodSeconds⁔(/*this*/ ж<ProbeApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TerminationGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
