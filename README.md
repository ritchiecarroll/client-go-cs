# client-go-cs

[![converted by go2cs](https://cdn.jsdelivr.net/gh/ritchiecarroll/go2cs@master/docs/images/go2cs-badge.svg)](https://go2cs.net)

[k8s.io/client-go](https://pkg.go.dev/k8s.io/client-go), the Go client library for Kubernetes, converted to C# by
[go2cs](https://github.com/ritchiecarroll/go2cs), together with the two modules its API is made of, `k8s.io/api` and
`k8s.io/apimachinery`.

This is C#, written by hand, over the converted library: creating two Pods and listing one by label, from
[demo/csharp/Program.cs](demo/csharp/Program.cs). No Kubernetes cluster was used: the client is the fake clientset.

```csharp
var client = fake.NewClientset();
var pods = client.CoreV1().Pods("default");

foreach (var p in new[] { Pod("front", "shop"), Pod("back", "stock") })
{
    var (created, createError) = pods.Create(ctx, p, new metav1.CreateOptions());
    Check("create", createError);
    Console.Write($"created {created.Value.Name}\n");
}

(var list, err) = pods.List(ctx, new metav1.ListOptions(LabelSelector: "app=shop"));
```

> [!IMPORTANT]
> **This is a work in progress, and a proof of what go2cs can do, i.e., produce operational .NET code transpiled from Go
> source, here the client library that Kubernetes itself is built on: a C# API generated from the Go code, not from an
> OpenAPI description. The code in this repository is _not_ intended to replace any existing Kubernetes client for
> .NET.** To work with Kubernetes in .NET, use the official
> [KubernetesClient](https://github.com/kubernetes-client/csharp). This repository is not affiliated with or endorsed by
> the Kubernetes project, the Cloud Native Computing Foundation or The Linux Foundation. Kubernetes is a registered
> trademark of The Linux Foundation; its name is used here only to say what was converted.

## Status

The status below is measured, and it changes as the work moves. It is stated as it is today, failures included. All
readings are linux/amd64, 2026-12-26 and 27, with the go2cs 1.26.12.1 tool and packages from nuget.org, Go 1.26.12, the
.NET 10 SDK and client-go, api and apimachinery v0.37.0. The tests also use go2cs's source, see [TESTS.md](TESTS.md). No
Kubernetes cluster was used.

| Stage | Reading |
|---|---|
| Conversion to C# (`go2cs -recurse=nuget`) | **completes**: 686 library packages |
| C# build of the 686 libraries | **builds**, 0 errors |
| C# build of the program that imports them all | **fails**, one name collision, see below |
| [The demo](demo/), written by hand in C# | output **byte-identical** to the same program in Go |
| [The modules' own tests](TESTS.md) | `api`: all 2,477 results match `go test`; `apimachinery`: 11,570 of 11,675 match, the rest are listed; `client-go`: 1,893 of 1,910 match, the rest are listed |
| windows and darwin | not measured |

The collision: the Go directory `discovery/cached` holds `package memory`, a deprecated forwarder, and has a child package
`memory`. go2cs gives both the C# name `memory_package` in one namespace, so a program that imports both does not build
(error CS0433). The libraries themselves build, and the demo imports neither.

## The demo

[demo/go/main.go](demo/go/main.go) and [demo/csharp/Program.cs](demo/csharp/Program.cs) do the same work and print the
same bytes: a fake clientset, a watch, two Pods, a list by label, an update, the three events, a not-found error, and a
round trip through JSON and through protobuf.

## What calling it from C# looks like today

The C# API is the Go API, and some of Go shows through.

**Methods are extension methods.** Each parent namespace needs its own `using`; without this one the compiler reports
that the clientset has no `CoreV1`:

```csharp
using go.k8s.io.client_go.kubernetes;
```

**Pointers are `ж<T>`.** `Ꮡ(value)` is the address of a value and `.Value` reads through a pointer. Neither `ж` nor `Ꮡ`
is on a common keyboard.

```csharp
var back = Ꮡ(new corev1.Pod());
```

**Interfaces are not implicit.** Where Go passes a `*Pod` as a `runtime.Object`, C# converts it. `As<T>` is a one-line
helper in the demo.

```csharp
Check("encode", codec.Encode(As<runtime.Object>(original), As<io.Writer>(text)));
```

**Go's own types.** Strings are `@string`, `nil` is `default!`, several results are a tuple, and receiving from a channel
is `ᐸꟷ`:

```csharp
var ev = ᐸꟷ(watcher.ResultChan());
```

## What is converted

The converter's own layout, nothing moved by hand: every library is under [pkg/](pkg/) at its Go import path. The three
modules this repository is about are at `pkg/k8s.io/client-go/`, `pkg/k8s.io/api/` and `pkg/k8s.io/apimachinery/`; the
rest of `pkg/` is what they need. [all/main.go](all/main.go) is the program the conversion was run on: it imports every
importable, non-internal package of the three modules. The program's own converted form is not included, for the
collision above.

The Go code behind it is 3,952 non-test files, 36.5 MB, from 55 modules. One of them, `github.com/google/uuid`, is not
converted here: go2cs references it as the package `nugetgo.github.com.google.uuid`. The checkout is about 320 MB, about 220 MB of it
one icon that the converter writes beside every library (git stores it once).

> [!NOTE]
> On Windows, clone into a short folder, or run `git config --global core.longpaths true` first: paths in this tree reach
> 186 characters.

The tree is converted for linux/amd64.

## Reproduce

Requirements: Go 1.26.12, the .NET 10 SDK, and, to convert again, the go2cs tool 1.26.12.1
(`dotnet tool install -g go2cs --version 1.26.12.1`). No clone of go2cs is needed.

```
# the native oracle
cd demo/go
go run .

# the C# demo, over the converted tree
cd ../csharp
dotnet build demo.csproj -c Release
dotnet ../../.artifacts/bin/<...>/Release/net10.0/demo.dll
```

**It is not a small build.** The demo needs 422 of the 686 converted libraries, and the `uuid` package. Measured on
linux/amd64 with 4 cores (`-m:2`), from a fresh copy of this tree and an empty package cache: the build took 33 minutes,
the build folders took 3.3 GB, and the demo's own output folder is 504 MB. The demo's project applies
[no-library-copies.targets](demo/no-library-copies.targets) to the libraries it references, and leaves out the packages'
debug symbols, so a plain `dotnet build` is enough. Without that file, each library copies its references into its own
folder: a plain build of the whole tree had reached 12 GB at 192 projects when it was stopped.

To convert the tree again, run go2cs from inside [all/](all/) with an empty output folder:

```
cd all
go2cs -recurse=nuget . <out>
```

## Licenses

The converted code is a derivative of the Go modules it comes from. [NOTICE.md](NOTICE.md) lists each module, its license
and where its notices are kept; the texts are in [LICENSES/](LICENSES/). This repository's own files are under the Apache
License 2.0 in [LICENSE](LICENSE).
