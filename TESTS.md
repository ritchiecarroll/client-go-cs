# Tests

The modules' own Go tests, converted to C# by go2cs and compared with `go test` result by result.

| Module | Test packages | Results compared | Match `go test` |
|---|---|---|---|
| `k8s.io/api` | 5 of 5 | 2,477 | **2,477**: 2,410 pass, 67 skip on both sides, 0 differ |
| `k8s.io/apimachinery` | 61 of 61 | 11,675 | **11,576**: 11,575 pass, 1 fails on both sides. 99 differ, 93 of them by name only |
| `k8s.io/client-go` | 66 of 66 | 1,910 | **1,895**: 1,872 pass, 23 fail on both sides. 15 differ |

A result is the pass, fail or skip of one Go test or subtest. Measured 2027-01-01 on linux/amd64 (4 cores, 16 GB) with
Go 1.26.12, the .NET SDK 10.0.405 and the go2cs 1.26.12.3 tool from nuget.org, on v0.37.0 of each module. No Kubernetes
cluster was used.

## What is and is not tested here

- **The run converts the module again, into its own folder.** It does not build the [pkg/](pkg/) tree committed in this
  repository.
- **The standard library comes from go2cs's source, not from nuget.org.** go2cs's test conversion needs that source, so
  the run used a clone of go2cs at the release commit `f23b0523c3`, which differs from the tag `nuget-1.26.12.3` only in
  documents and version numbers.
- **`go test` ran with the build tags `purego`, `safe` and `noasm`**, which go2cs sets so that both sides compile the
  same Go files.
- The C# tests ran in the Release configuration with tiered compilation off.
- Benchmarks and `Example` functions are not run, and are not counted.
- windows and darwin are not measured.

## k8s.io/api

No result differs. The whole run, conversion and builds included, took 14 minutes.

| Package | Results | What the tests do |
|---|---|---|
| `k8s.io/api` | 2,428 | read and write back stored objects of the API types (1,160, of which 67 skip), check each type's OpenAPI name (752), encode and decode random objects (516) |
| `k8s.io/api/core/v1` | 37 | helpers on resource names, taints, tolerations and containers |
| `k8s.io/api/extensions/v1beta1` | 1 | a removed protobuf field stays reserved |
| `k8s.io/api/networking/v1` | 1 | a removed protobuf field stays reserved |
| `k8s.io/api/resource/v1` | 10 | validation of device attributes and network device data |

## k8s.io/apimachinery

61 test packages ran in 52 minutes. 56 match on every result. These five do not:

| Package (under `pkg/util/`) | What differs | What was found |
|---|---|---|
| `strategicpatch` | 93 of 5,958 results do not pair up by name | The test names list fields in map order, so every run names them differently. With the fields sorted, all 93 pair with the same result. |
| `framer` | 1 result passes in Go and fails in C# | `TestReadClientTimeout`: the client's 500 ms timeout runs out before the response headers of the first request arrive. It did so in four of four runs. With `DOTNET_JITMinOpts=1` in the environment, which makes .NET compile code faster on its first run, it passed in three of three. The 500 ms stands against a first request that already takes about 360 ms in a plain `net/http` program on the same machine, with go2cs 1.26.12.1, 1.26.12.2 and 1.26.12.3 alike (Go: under 1 ms). |
| `naming` | 5 results fail in Go and pass in C# | `go test` fails all five from the published module: the code cuts a file's path after `/src/`, and the module copy has no such folder. The converted tests run under a folder that has one, `src/<import path>`. |
| `managedfields` | no comparison | `go test` stops at start-up: the tests read `api/openapi-spec/swagger.json` from the Kubernetes repository, which the published module does not have. The converted tests stop with the same panic. |
| `managedfields/internal` | no comparison | The same missing file. |

One failure is the same on both sides and comes from the machine: `TestProxierWithNoProxyCIDR` fails where proxy
environment variables are set, as they were here.

## k8s.io/client-go

66 test packages ran. 61 match on every result, one has only an `Example` function and so has no result to compare, and
these four do not match:

| Package | What differs | What was found |
|---|---|---|
| `rest` | 6 results pass in Go and fail in C#, in both of two runs | `TestRequestLogging` (5): a log line names another file and line than Go's, a [known caller-depth difference](https://github.com/ritchiecarroll/go2cs/blob/nuget-1.26.12.3/docs/KnownIssues.md#caller-depth-through-an-inlined-local-function). `TestReconnectBrokenTCP` (1): the first request of a TLS connection does not answer within the test's 1 s client timeout, as [the first TLS handshake is slow](https://github.com/ritchiecarroll/go2cs/blob/nuget-1.26.12.3/docs/KnownIssues.md#the-first-tls-handshake-in-a-process-is-slow). With `DOTNET_JITMinOpts=1` in the environment all 424 results of the package match. |
| `tools/cache` | 1 result passes in Go and fails in C# | `TestReflectorListExtract` waits for objects it dropped to be collected, and does not finish within the 15-minute per-test deadline, a [known difference](https://github.com/ritchiecarroll/go2cs/blob/nuget-1.26.12.3/docs/KnownIssues.md#converted-tests-that-check-collection). |
| `transport` | 7 results pass in Go and fail in C# | TLS cache tests that depend on when an object is collected. With the test host built with optimization, which is what go2cs's `-test-optimize` option does, all 145 results of the package match. For that run the property was set by hand in the test project. |
| `util/workqueue` | 1 result passes in Go and fails in C# | `TestDeduping` has a race of its own that is nanoseconds wide in Go and milliseconds wide on a first pass in .NET ([known](https://github.com/ritchiecarroll/go2cs/blob/nuget-1.26.12.3/docs/KnownIssues.md#the-first-tls-handshake-in-a-process-is-slow)): the queued item then never arrives, and the test waits until the 15-minute deadline. It did so in both of two runs. |

The 23 failures that are the same on both sides come from the published module and the machine:

- 22 are in `plugin/pkg/client/auth/exec`. The tests run `testdata/test-plugin.sh`, and the published module does not
  keep its execute bit. With the bit set, in the module copy and in the converted tests' `testdata`, Go and C# match on
  all 369 results the package then has.
- One is `TestGetListener` in `tools/portforward`: the machine has no IPv6.

The counts are of the published module and a default build: the `DOTNET_JITMinOpts`, `transport` and execute-bit re-runs
are not in them.

Since go2cs 1.26.12.1, whose readings this page had before, `apimachinery`'s `runtime` package and `client-go`'s
`tools/record` match `go test`, and `kubernetes_test`, which holds only external test files, is converted with the rest
of the module.

## Run it

On linux, with Go 1.26.12, the .NET 10 SDK and the go2cs 1.26.12.3 tool:

```sh
git clone --depth 1 --branch nuget-1.26.12.3 https://github.com/ritchiecarroll/go2cs.git
go mod download k8s.io/api@v0.37.0          # for apimachinery, name it in this line and the next
cp -r "$(go env GOMODCACHE)/k8s.io/api@v0.37.0" api-src
chmod -R u+w api-src

export GoTargetOS=linux CGO_ENABLED=0
export CreateHardLinksForCopyLocalIfPossible=true   # saves disk in the .NET build
go2cs -tests -recurse -test-action all -test-timeout 40m -go2cspath "$PWD/go2cs/src" api-src api-out
```

Each test package gets a `go2cs_test_comparison.json` beside its converted tests under `api-out/src/`, with both sides'
result for every name.

For `client-go` that one command ran out of memory on this machine with go2cs 1.26.12.1, after 9 packages had finished,
and was not tried again. Its packages were read by converting the module once and then comparing one package at a time,
with `client-go-src` copied as above:

```sh
go2cs -tests -recurse -test-action convert -go2cspath "$PWD/go2cs/src" client-go-src client-go-out
p=tools/cache    # then each test package in turn
go2cs -tests -test-action compare -test-timeout 40m -go2cspath "$PWD/go2cs/src" \
    client-go-src/$p client-go-out/src/k8s.io/client-go/$p
```

Each package's test build takes about 200 MB, under its `bin/tests` and `obj/tests`.
