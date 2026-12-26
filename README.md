# client-go-cs

[![converted by go2cs](https://cdn.jsdelivr.net/gh/ritchiecarroll/go2cs@master/docs/images/go2cs-badge.svg)](https://go2cs.net)

[k8s.io/client-go](https://pkg.go.dev/k8s.io/client-go), the Go client library for Kubernetes, converted to C# by
[go2cs](https://github.com/ritchiecarroll/go2cs), together with the two modules its API is made of, `k8s.io/api` and
`k8s.io/apimachinery`.

> [!IMPORTANT]
> **This is a work in progress, and a proof of what go2cs can do, i.e., produce operational .NET code transpiled from Go
> source, here the client library that Kubernetes itself is built on: a C# API generated from the Go code, not from an
> OpenAPI description. The code in this repository is _not_ intended to replace any existing Kubernetes client for
> .NET.** To work with Kubernetes in .NET, use the official
> [KubernetesClient](https://github.com/kubernetes-client/csharp). This repository is not affiliated with or endorsed by
> the Kubernetes project, the Cloud Native Computing Foundation or The Linux Foundation. Kubernetes is a registered
> trademark of The Linux Foundation; its name is used here only to say what was converted.

## Status

The converted code is being prepared and is not here yet. It arrives with its measured status: what builds, how its own
tests compare with `go test`, and a small C# program that calls it.
