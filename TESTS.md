# Tests

The modules' own Go tests, converted to C# by go2cs and compared with `go test` result by result.

| Module | Test packages | Results compared | Match `go test` |
|---|---|---|---|
| `k8s.io/api` | 5 of 5 | 2,477 | **2,477**: 2,410 pass, 67 skip on both sides, 0 differ |
| `k8s.io/apimachinery` | 61 of 61 | 11,675 | **11,570**: 11,567 pass, 3 fail on both sides. 105 differ, 93 of them by name only |
| `k8s.io/client-go` | | | not yet run |

A result is the pass, fail or skip of one Go test or subtest. Measured 2026-12-27 on linux/amd64 (4 cores, 16 GB) with
Go 1.26.12, the .NET SDK 10.0.405 and the go2cs 1.26.12.1 tool from nuget.org, on v0.37.0 of each module. No Kubernetes
cluster was used.

## What is and is not tested here

- **The run converts the module again, into its own folder.** It does not build the [pkg/](pkg/) tree committed in this
  repository.
- **The standard library comes from go2cs's source, not from nuget.org.** go2cs's test conversion needs that source, so
  the run used a clone of go2cs at the release tag `nuget-1.26.12.1`.
- **`go test` ran with the build tags `purego`, `safe` and `noasm`**, which go2cs sets so that both sides compile the
  same Go files.
- The C# tests ran in the Release configuration with tiered compilation off.
- Benchmarks and `Example` functions are not run, and are not counted.
- windows and darwin are not measured.

## k8s.io/api

No result differs. The whole run, conversion and builds included, took 21 minutes.

| Package | Results | What the tests do |
|---|---|---|
| `k8s.io/api` | 2,428 | read and write back stored objects of the API types (1,160, of which 67 skip), check each type's OpenAPI name (752), encode and decode random objects (516) |
| `k8s.io/api/core/v1` | 37 | helpers on resource names, taints, tolerations and containers |
| `k8s.io/api/extensions/v1beta1` | 1 | a removed protobuf field stays reserved |
| `k8s.io/api/networking/v1` | 1 | a removed protobuf field stays reserved |
| `k8s.io/api/resource/v1` | 10 | validation of device attributes and network device data |

## k8s.io/apimachinery

61 test packages ran in 73 minutes. 55 match on every result. These six do not:

| Package (under `pkg/util/`) | What differs | What was found |
|---|---|---|
| `strategicpatch` | 93 of 5,958 results do not pair up by name | The test names list fields in map order, so every run names them differently. With the fields sorted, all 93 pair with the same result. |
| `runtime` | 8 results pass in Go and fail in C# | `TestHandleError` (7): with klog's call-stack helper, the log line names `testing.go`, not the line of the call. `TestHandleCrashLog` (1): the stack trace has no `+0x` offsets, which the test requires. |
| `framer` | 1 result passes in Go and fails in C# | `TestReadClientTimeout`: the client's 500 ms timeout ran out before the response headers arrived. The package then passed 6 times in a row. The cause is not established. |
| `naming` | 3 results fail in Go and pass in C# | `go test` fails all five subtests from the published module. go2cs's `runtime.Caller` names files by import path, where Go names them by their path on disk, so the three subtests that skip this package by its import path pass in C#. The other two fail on both sides. |
| `managedfields` | no comparison | `go test` stops at start-up: the tests read `api/openapi-spec/swagger.json` from the Kubernetes repository, which the published module does not have. |
| `managedfields/internal` | no comparison | The same missing file. |

In the two `managedfields` packages the C# tests report 139 results, which are not in the counts above: 97 pass, and 42
fail for the same missing file.

One failure is the same on both sides and comes from the machine: `TestProxierWithNoProxyCIDR` fails where proxy
environment variables are set, as they were here, and passes without them.

## Run it

On linux, with Go 1.26.12, the .NET 10 SDK and the go2cs 1.26.12.1 tool:

```sh
git clone --depth 1 --branch nuget-1.26.12.1 https://github.com/ritchiecarroll/go2cs.git
go mod download k8s.io/api@v0.37.0          # for apimachinery, name it in this line and the next
cp -r "$(go env GOMODCACHE)/k8s.io/api@v0.37.0" api-src
chmod -R u+w api-src

export GoTargetOS=linux CGO_ENABLED=0
export CreateHardLinksForCopyLocalIfPossible=true   # saves disk in the .NET build
go2cs -tests -recurse -test-action all -test-timeout 40m -go2cspath "$PWD/go2cs/src" api-src api-out
```

Each test package gets a `go2cs_test_comparison.json` beside its converted tests under `api-out/src/`, with both sides'
result for every name.
