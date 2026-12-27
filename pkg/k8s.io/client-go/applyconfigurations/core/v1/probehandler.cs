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

partial struct ProbeHandlerApplyConfiguration {
    public ж<ExecActionApplyConfiguration> Exec; /*`json:"exec,omitempty"`*/
    public ж<HTTPGetActionApplyConfiguration> HTTPGet; /*`json:"httpGet,omitempty"`*/
    public ж<TCPSocketActionApplyConfiguration> TCPSocket; /*`json:"tcpSocket,omitempty"`*/
    public ж<GRPCActionApplyConfiguration> GRPC; /*`json:"grpc,omitempty"`*/
}

public static ж<ProbeHandlerApplyConfiguration> ProbeHandler() {
    return Ꮡ(new ProbeHandlerApplyConfiguration());
}

internal static ж<ProbeHandlerApplyConfiguration> WithExec⁔(/*this*/ ж<ProbeHandlerApplyConfiguration> Ꮡb, ж<ExecActionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Exec = value;
    return Ꮡb;
}

internal static ж<ProbeHandlerApplyConfiguration> WithHTTPGet⁔(/*this*/ ж<ProbeHandlerApplyConfiguration> Ꮡb, ж<HTTPGetActionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.HTTPGet = value;
    return Ꮡb;
}

internal static ж<ProbeHandlerApplyConfiguration> WithTCPSocket⁔(/*this*/ ж<ProbeHandlerApplyConfiguration> Ꮡb, ж<TCPSocketActionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.TCPSocket = value;
    return Ꮡb;
}

internal static ж<ProbeHandlerApplyConfiguration> WithGRPC⁔(/*this*/ ж<ProbeHandlerApplyConfiguration> Ꮡb, ж<GRPCActionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.GRPC = value;
    return Ꮡb;
}

} // end v1_package
