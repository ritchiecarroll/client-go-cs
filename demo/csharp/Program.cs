// The client-go API over the fake clientset, called from hand-written C#. No cluster is used.
// The same program in Go is ../go/main.go; the two print the same bytes.
using System;
using System.Collections.Generic;
using go;
// Go methods are C# extension methods, seen only when their namespace is imported.
using go.k8s.io.apimachinery.pkg;
using go.k8s.io.apimachinery.pkg.api;
using go.k8s.io.apimachinery.pkg.runtime.serializer;
using go.k8s.io.client_go.kubernetes;
using go.k8s.io.client_go.kubernetes.typed.core;
using static go.builtin;
using bytes = go.bytes_package;
using context = go.context_package;
using sha256 = go.crypto.sha256_package;
using io = go.io_package;
using corev1 = go.k8s.io.api.core.v1_package;
using resource = go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using json = go.k8s.io.apimachinery.pkg.runtime.serializer.json_package;
using protobuf = go.k8s.io.apimachinery.pkg.runtime.serializer.protobuf_package;
using fake = go.k8s.io.client_go.kubernetes.fake_package;
using scheme = go.k8s.io.client_go.kubernetes.scheme_package;

var ctx = context.Background();
var client = fake.NewClientset();
var pods = client.CoreV1().Pods("default");

var (watcher, err) = pods.Watch(ctx, new metav1.ListOptions());
Check("watch", err);

foreach (var p in new[] { Pod("front", "shop"), Pod("back", "stock") })
{
    var (created, createError) = pods.Create(ctx, p, new metav1.CreateOptions());
    Check("create", createError);
    Console.Write($"created {created.Value.Name}\n");
}

(var list, err) = pods.List(ctx, new metav1.ListOptions(LabelSelector: "app=shop"));
Check("list", err);
var names = new List<string>();

foreach (var (_, p) in range(list.Value.Items))
    names.Add(p.Name.ToString());

names.Sort(StringComparer.Ordinal);
Console.Write($"app=shop: [{string.Join(' ', names)}]\n");

(var front, err) = pods.Get(ctx, "front", new metav1.GetOptions());
Check("get", err);
front.Value.Labels["tier"] = "edge";
(_, err) = pods.Update(ctx, front, new metav1.UpdateOptions());
Check("update", err);

for (var i = 0; i < 3; i++)
{
    var ev = ᐸꟷ(watcher.ResultChan());
    var p = ev.Object._<ж<corev1.Pod>>();
    Console.Write($"event {ev.Type} {p.Value.Name} tier={p.Value.Labels["tier"]}\n");
}

watcher.Stop();

(_, err) = pods.Get(ctx, "missing", new metav1.GetOptions());
Console.Write($"missing: {err.Error()}\n");

var codec = json.NewSerializerWithOptions(As<json.MetaFactory>(json.DefaultMetaFactory),
    As<runtime.ObjectCreater>(scheme.Scheme), As<runtime.ObjectTyper>(scheme.Scheme), new json.SerializerOptions());
var wire = protobuf.NewSerializer(As<runtime.ObjectCreater>(scheme.Scheme), As<runtime.ObjectTyper>(scheme.Scheme));
var original = Pod("front", "shop");

var text = Ꮡ(new bytes.Buffer());
Check("encode", codec.Encode(As<runtime.Object>(original), As<io.Writer>(text)));
Console.Write("json " + ((@string)text.Bytes()).ToString());
var back = Ꮡ(new corev1.Pod());
(_, _, err) = codec.Decode(text.Bytes(), default!, As<runtime.Object>(back));
Check("decode json", err);
var cpu = back.Value.Spec.Containers[0].Resources.Requests[corev1.ResourceCPU];
Console.Write($"from json: {back.Value.Name} {back.Value.Spec.Containers[0].Image} {Ꮡ(cpu).String()}\n");

var packed = Ꮡ(new bytes.Buffer());
Check("encode", wire.Encode(As<runtime.Object>(original), As<io.Writer>(packed)));
var hash = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(packed.Bytes().ToArray()));
Console.Write($"protobuf {len(packed.Bytes())} bytes sha256 {hash}\n");
var decoded = Ꮡ(new corev1.Pod());
(_, _, err) = wire.Decode(packed.Bytes(), default!, As<runtime.Object>(decoded));
Check("decode protobuf", err);
var memory = decoded.Value.Spec.Containers[0].Resources.Requests[corev1.ResourceMemory];
Console.Write($"from protobuf: {decoded.Value.Name} {decoded.Value.Labels["app"]} {Ꮡ(memory).String()}\n");

// A Go value handed to an interface parameter, as Go does by itself.
static T As<T>(object value) => value._<T>();

static ж<corev1.Pod> Pod(string name, string app) => Ꮡ(new corev1.Pod(
    TypeMeta: new metav1.TypeMeta(APIVersion: "v1", Kind: "Pod"),
    ObjectMeta: new metav1.ObjectMeta(Name: name, Namespace: "default",
        Labels: new map<@string, @string> { ["app"] = app, ["tier"] = "web" }),
    Spec: new corev1.PodSpec(Containers: slice<corev1.Container>([new(
        Name: "server",
        Image: "nginx:1.27",
        Resources: new corev1.ResourceRequirements(Requests: new corev1.ResourceList(
            new map<corev1.ResourceName, resource.Quantity>
            {
                [corev1.ResourceCPU] = resource.MustParse("250m"),
                [corev1.ResourceMemory] = resource.MustParse("64Mi"),
            })))]))));

static void Check(string step, error err)
{
    if (err != default!)
    {
        Console.Write($"{step}: {err.Error()}\n");
        Environment.Exit(1);
    }
}
