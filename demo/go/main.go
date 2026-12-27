// demo: the client-go API over the fake clientset. It is not part of k8s.io/client-go. No cluster is used.
package main

import (
	"bytes"
	"context"
	"crypto/sha256"
	"fmt"
	"io"
	"os"
	"sort"

	corev1 "k8s.io/api/core/v1"
	"k8s.io/apimachinery/pkg/api/resource"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	"k8s.io/apimachinery/pkg/runtime/serializer/json"
	"k8s.io/apimachinery/pkg/runtime/serializer/protobuf"
	"k8s.io/client-go/kubernetes/fake"
	"k8s.io/client-go/kubernetes/scheme"
)

func pod(name, app string) *corev1.Pod {
	return &corev1.Pod{
		TypeMeta:   metav1.TypeMeta{APIVersion: "v1", Kind: "Pod"},
		ObjectMeta: metav1.ObjectMeta{Name: name, Namespace: "default", Labels: map[string]string{"app": app, "tier": "web"}},
		Spec: corev1.PodSpec{Containers: []corev1.Container{{
			Name:  "server",
			Image: "nginx:1.27",
			Resources: corev1.ResourceRequirements{
				Requests: corev1.ResourceList{corev1.ResourceCPU: resource.MustParse("250m"), corev1.ResourceMemory: resource.MustParse("64Mi")},
			},
		}}},
	}
}

func check(step string, err error) {
	if err != nil {
		fmt.Println(step+":", err)
		os.Exit(1)
	}
}

func main() {
	ctx := context.Background()
	client := fake.NewClientset()
	pods := client.CoreV1().Pods("default")

	watcher, err := pods.Watch(ctx, metav1.ListOptions{})
	check("watch", err)
	defer watcher.Stop()

	for _, p := range []*corev1.Pod{pod("front", "shop"), pod("back", "stock")} {
		created, err := pods.Create(ctx, p, metav1.CreateOptions{})
		check("create", err)
		fmt.Println("created", created.Name)
	}

	list, err := pods.List(ctx, metav1.ListOptions{LabelSelector: "app=shop"})
	check("list", err)
	names := []string{}
	for _, p := range list.Items {
		names = append(names, p.Name)
	}
	sort.Strings(names)
	fmt.Println("app=shop:", names)

	front, err := pods.Get(ctx, "front", metav1.GetOptions{})
	check("get", err)
	front.Labels["tier"] = "edge"
	_, err = pods.Update(ctx, front, metav1.UpdateOptions{})
	check("update", err)

	for i := 0; i < 3; i++ {
		event := <-watcher.ResultChan()
		p := event.Object.(*corev1.Pod)
		fmt.Println("event", event.Type, p.Name, "tier="+p.Labels["tier"])
	}

	_, err = pods.Get(ctx, "missing", metav1.GetOptions{})
	fmt.Println("missing:", err)

	codec := json.NewSerializerWithOptions(json.DefaultMetaFactory, scheme.Scheme, scheme.Scheme, json.SerializerOptions{})
	wire := protobuf.NewSerializer(scheme.Scheme, scheme.Scheme)
	original := pod("front", "shop")

	text := encode(codec, original)
	fmt.Print("json ", string(text))
	back := &corev1.Pod{}
	_, _, err = codec.Decode(text, nil, back)
	check("decode json", err)
	cpu := back.Spec.Containers[0].Resources.Requests[corev1.ResourceCPU]
	fmt.Println("from json:", back.Name, back.Spec.Containers[0].Image, cpu.String())

	packed := encode(wire, original)
	fmt.Printf("protobuf %d bytes sha256 %x\n", len(packed), sha256.Sum256(packed))
	decoded := &corev1.Pod{}
	_, _, err = wire.Decode(packed, nil, decoded)
	check("decode protobuf", err)
	memory := decoded.Spec.Containers[0].Resources.Requests[corev1.ResourceMemory]
	fmt.Println("from protobuf:", decoded.Name, decoded.Labels["app"], memory.String())
}

func encode(e interface {
	Encode(runtime.Object, io.Writer) error
}, o runtime.Object) []byte {
	buffer := &bytes.Buffer{}
	check("encode", e.Encode(o, buffer))
	return buffer.Bytes()
}
