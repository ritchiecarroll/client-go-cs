/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg;

partial class runtime_package {

partial struct TypeMeta {
    public @string APIVersion; /*`json:"apiVersion,omitempty" yaml:"apiVersion,omitempty" protobuf:"bytes,1,opt,name=apiVersion"`*/
    public @string Kind; /*`json:"kind,omitempty" yaml:"kind,omitempty" protobuf:"bytes,2,opt,name=kind"`*/
}

public static readonly @string ContentTypeJSON = "application/json"u8;
public static readonly @string ContentTypeYAML = "application/yaml"u8;
public static readonly @string ContentTypeProtobuf = "application/vnd.kubernetes.protobuf"u8;
public static readonly @string ContentTypeCBOR = "application/cbor"u8;
public static readonly @string ContentTypeCBORSequence = "application/cbor-seq"u8;

partial struct RawExtension {
    public slice<byte> Raw; /*`json:"-" protobuf:"bytes,1,opt,name=raw"`*/
    public Object Object; /*`json:"-"`*/
}

partial struct Unknown {
    /*embed*/ public TypeMeta TypeMeta; /*`json:"" protobuf:"bytes,1,opt,name=typeMeta"`*/
    public slice<byte> Raw; /*`json:"-" protobuf:"bytes,2,opt,name=raw"`*/
    public @string ContentEncoding; /*`protobuf:"bytes,3,opt,name=contentEncoding"`*/
    public @string ContentType; /*`protobuf:"bytes,4,opt,name=contentType"`*/
}

} // end runtime_package
