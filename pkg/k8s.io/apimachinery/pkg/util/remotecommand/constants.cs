/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using time = time_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class remotecommand_package {

public static time.Duration DefaultStreamCreationTimeout => /* 30 * time.Second */ 30000000000;
public static readonly @string StreamProtocolV1Name = "channel.k8s.io"u8;
public static readonly @string StreamProtocolV2Name = "v2.channel.k8s.io"u8;
public static readonly @string StreamProtocolV3Name = "v3.channel.k8s.io"u8;
public static readonly @string StreamProtocolV4Name = "v4.channel.k8s.io"u8;
public static readonly @string StreamProtocolV5Name = "v5.channel.k8s.io"u8;
public static readonly metav1.StatusReason NonZeroExitCodeReason = "NonZeroExitCode"u8;
public static readonly metav1.CauseType ExitCodeCauseType = "ExitCode"u8;
public static UntypedInt StreamStdIn => 0;
public static UntypedInt StreamStdOut => 1;
public static UntypedInt StreamStdErr => 2;
public static UntypedInt StreamErr => 3;
public static UntypedInt StreamResize => 4;
public static UntypedInt StreamClose => 255;

public static readonly ж<slice<@string>> ᏑSupportedStreamingProtocols = new StaticBox<slice<@string>>([StreamProtocolV4Name, StreamProtocolV3Name, StreamProtocolV2Name, StreamProtocolV1Name]);
public static ref slice<@string> SupportedStreamingProtocols => ref ((StaticBox<slice<@string>>)ᏑSupportedStreamingProtocols).ValueSlot;

} // end remotecommand_package
