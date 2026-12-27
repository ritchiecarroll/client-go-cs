# Tests

The modules' own Go tests, converted to C# by go2cs and compared with `go test` result by result.

| Module | Test packages | Results compared | Match `go test` |
|---|---|---|---|
| `k8s.io/api` | 5 of 5 | 2,477 | **2,477**: 2,410 pass, 67 skip on both sides, 0 differ |
| `k8s.io/apimachinery` | | | not yet run |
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

## Run it

On linux, with Go 1.26.12, the .NET 10 SDK and the go2cs 1.26.12.1 tool:

```sh
git clone --depth 1 --branch nuget-1.26.12.1 https://github.com/ritchiecarroll/go2cs.git
go mod download k8s.io/api@v0.37.0
cp -r "$(go env GOMODCACHE)/k8s.io/api@v0.37.0" api-src
chmod -R u+w api-src

export GoTargetOS=linux CGO_ENABLED=0
export CreateHardLinksForCopyLocalIfPossible=true   # saves disk in the .NET build
go2cs -tests -recurse -test-action all -test-timeout 40m -go2cspath "$PWD/go2cs/src" api-src api-out
```

Each test package gets a `go2cs_test_comparison.json` beside its converted tests under `api-out/src/`, with both sides'
result for every name.
