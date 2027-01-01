// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
global using bufferꓸRingGrowing = go.k8s.io.utils.buffer_package.TypedRingGrowing<object>;
global using klogꓸLogger = go.github.com.go_logr.logr_package.Logger;
using context = go.context_package;
using labels = go.k8s.io.apimachinery.pkg.labels_package;
using logr = go.github.com.go_logr.logr_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using time = go.time_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.cache_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
[assembly: GoDynamicTypeLift("696e746572666163657b53687574646f776e4368616e2829203c2d6368616e207374727563747b7d7d", "ShutDownEventHandler_type")]
[assembly: GoDynamicTypeLift("7374727563747b6d65747269637350726f7669646572206b38732e696f2f636c69656e742d676f2f746f6f6c732f63616368652e4d65747269637350726f76696465723b2073657450726f7669646572732073796e632e4f6e63657d", "metricsFactoryᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b73796e632e4d757465783b206e616d6573206d61705b737472696e675d2a6b38732e696f2f636c69656e742d676f2f746f6f6c732f63616368652e496e666f726d65724e616d657d", "informerNameRegistryᴛ1")]
[assembly: GoTypeAlias("StoreOption", "System.Action<go.ж<go.k8s.io.client_go.tools.cache_package.cache>>")]
[assembly: GoTypeAlias("ThreadSafeStoreOption", "System.Action<go.ж<go.k8s.io.client_go.tools.cache_package.threadSafeMap>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement(typeof(DeletedObject<,>), typeof(go.k8s.io.client_go.tools.cache_package.Object))]
[assembly: GoImplement(typeof(typedIndexer<>), typeof(Indexer))]
[assembly: GoImplement(typeof(typedIndexer<>), typeof(Indexer), Promoted = true)]
[assembly: GoImplement(typeof(typedIndexer<>), typeof(KeyListerGetter))]
[assembly: GoImplement(typeof(typedIndexer<>), typeof(ReflectorStore))]
[assembly: GoImplement(typeof(typedIndexer<>), typeof(TypedIndexer<>))]
[assembly: GoImplement(typeof(typedIndexer<>), typeof(TypedIndexer<>), Pointer = true)]
[assembly: GoImplement(typeof(typedResourceEventHandler<,>), typeof(ResourceEventHandler), Pointer = true)]
[assembly: GoImplement(typeof(typedSharedIndexInformer<,>), typeof(Controller))]
[assembly: GoImplement(typeof(typedSharedIndexInformer<,>), typeof(ResourceEventHandlerRegistration))]
[assembly: GoImplement(typeof(typedSharedIndexInformer<,>), typeof(SharedIndexInformer))]
[assembly: GoImplement(typeof(typedSharedIndexInformer<,>), typeof(SharedIndexInformer), Promoted = true)]
[assembly: GoImplement(typeof(typedSharedIndexInformer<,>), typeof(TypedSharedIndexInformer<,>), Pointer = true)]
[assembly: GoImplement<Config, ListerWatcher>(Promoted = true)]
[assembly: GoImplement<Config, ListerWatcher>]
[assembly: GoImplement<Config, Queue>(Promoted = true)]
[assembly: GoImplement<Config, Queue>]
[assembly: GoImplement<Config, ResourceEventHandlerRegistration>]
[assembly: GoImplement<DeltaFIFO, DoneChecker>(Pointer = true)]
[assembly: GoImplement<DeltaFIFO, Queue>(Pointer = true)]
[assembly: GoImplement<DeltaFIFO, ReflectorStore>(Pointer = true)]
[assembly: GoImplement<DeltaFIFO, ResourceEventHandlerRegistration>(Pointer = true)]
[assembly: GoImplement<DeltaFIFO, TransformingStore>(Pointer = true)]
[assembly: GoImplement<ExpirationCache, KeyGetter>(Pointer = true)]
[assembly: GoImplement<ExpirationCache, KeyLister>(Pointer = true)]
[assembly: GoImplement<ExpirationCache, KeyListerGetter>(Pointer = true)]
[assembly: GoImplement<ExpirationCache, ReflectorStore>(Pointer = true)]
[assembly: GoImplement<ExpirationCache, Store>(Pointer = true)]
[assembly: GoImplement<FIFO, DoneChecker>(Pointer = true)]
[assembly: GoImplement<FIFO, Queue>(Pointer = true)]
[assembly: GoImplement<FIFO, ReflectorStore>(Pointer = true)]
[assembly: GoImplement<FIFO, ResourceEventHandlerRegistration>(Pointer = true)]
[assembly: GoImplement<FakeCustomStore, KeyGetter>(Pointer = true)]
[assembly: GoImplement<FakeCustomStore, KeyLister>(Pointer = true)]
[assembly: GoImplement<FakeCustomStore, KeyListerGetter>(Pointer = true)]
[assembly: GoImplement<FakeCustomStore, ReflectorStore>(Pointer = true)]
[assembly: GoImplement<FakeCustomStore, Store>(Pointer = true)]
[assembly: GoImplement<FakeExpirationPolicy, ExpirationPolicy>(Pointer = true)]
[assembly: GoImplement<FilteringResourceEventHandler, ResourceEventHandler>(Pointer = true)]
[assembly: GoImplement<FilteringResourceEventHandler, ResourceEventHandler>]
[assembly: GoImplement<Heap, KeyGetter>(Pointer = true)]
[assembly: GoImplement<Heap, KeyLister>(Pointer = true)]
[assembly: GoImplement<Heap, KeyListerGetter>(Pointer = true)]
[assembly: GoImplement<Indexer, ReflectorStore>]
[assembly: GoImplement<KeyError, error>]
[assembly: GoImplement<ListWatch, Lister>(Pointer = true)]
[assembly: GoImplement<ListWatch, ListerWatcher>(Pointer = true)]
[assembly: GoImplement<ListWatch, ListerWatcherWithContext>(Pointer = true)]
[assembly: GoImplement<ListWatch, ListerWithContext>(Pointer = true)]
[assembly: GoImplement<ListWatch, Watcher>(Pointer = true)]
[assembly: GoImplement<ListWatch, WatcherWithContext>(Pointer = true)]
[assembly: GoImplement<RealFIFO, DoneChecker>(Pointer = true)]
[assembly: GoImplement<RealFIFO, Queue>(Pointer = true)]
[assembly: GoImplement<RealFIFO, QueueWithBatch>(Pointer = true)]
[assembly: GoImplement<RealFIFO, ReflectorBookmarkStore>(Pointer = true)]
[assembly: GoImplement<RealFIFO, ReflectorStore>(Pointer = true)]
[assembly: GoImplement<RealFIFO, ResourceEventHandlerRegistration>(Pointer = true)]
[assembly: GoImplement<RealFIFO, TransformingStore>(Pointer = true)]
[assembly: GoImplement<ResourceEventHandlerDetailedFuncs, ResourceEventHandler>(Pointer = true)]
[assembly: GoImplement<ResourceEventHandlerDetailedFuncs, ResourceEventHandler>]
[assembly: GoImplement<ResourceEventHandlerFuncs, ResourceEventHandler>(Pointer = true)]
[assembly: GoImplement<ResourceEventHandlerFuncs, ResourceEventHandler>]
[assembly: GoImplement<Store, KeyListerGetter>]
[assembly: GoImplement<Store, ReflectorStore>]
[assembly: GoImplement<TTLPolicy, ExpirationPolicy>(Pointer = true)]
[assembly: GoImplement<TransactionError, error>(Pointer = true)]
[assembly: GoImplement<TypedResourceEventHandlerDetailedFuncs<ж<go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape>, TypedResourceEventHandler<ж<go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape>>]
[assembly: GoImplement<TypedResourceEventHandlerFuncs<ж<go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape>, TypedResourceEventHandler<ж<go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape>>]
[assembly: GoImplement<UndeltaStore, KeyListerGetter>]
[assembly: GoImplement<UndeltaStore, Store>(Pointer = true)]
[assembly: GoImplement<VeryShortWatchError, error>(Pointer = true)]
[assembly: GoImplement<cache, Indexer>(Pointer = true)]
[assembly: GoImplement<cache, Store>(Pointer = true)]
[assembly: GoImplement<controller, Controller>(Pointer = true)]
[assembly: GoImplement<defaultCacheMutationDetector, MutationDetector>(Pointer = true)]
[assembly: GoImplement<dummyController, Controller>(Pointer = true)]
[assembly: GoImplement<dummyMutationDetector, MutationDetector>]
[assembly: GoImplement<etcdObjectVersioner, ResourceVersionComparator>]
[assembly: GoImplement<fakeThreadSafeMap, KeyLister>]
[assembly: GoImplement<fakeThreadSafeMap, ThreadSafeStore>(Pointer = true)]
[assembly: GoImplement<genericLister, GenericLister>(Pointer = true)]
[assembly: GoImplement<genericNamespaceLister, GenericNamespaceLister>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.tools.cache.synctrack_package.SingleFileTracker, DoneChecker>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.Clock>]
[assembly: GoImplement<heapData, go.container.heap_package.Interface>(Pointer = true)]
[assembly: GoImplement<initialEventsEndBookmarkTicker, go.k8s.io.utils.clock_package.Ticker>(Promoted = true)]
[assembly: GoImplement<listWatcherWithWatchListSemanticsWrapper, ListerWatcher>(Pointer = true)]
[assembly: GoImplement<listWatcherWithWatchListSemanticsWrapper, ListerWatcher>]
[assembly: GoImplement<listWatcherWithWatchListSemanticsWrapper, ListerWatcherWithContext>]
[assembly: GoImplement<listerWatcherWrapper, ListerWatcherWithContext>]
[assembly: GoImplement<listerWatcherWrapper, ListerWithContext>(Promoted = true)]
[assembly: GoImplement<listerWatcherWrapper, WatcherWithContext>(Promoted = true)]
[assembly: GoImplement<listerWrapper, ListerWithContext>]
[assembly: GoImplement<mutationCache, MutationCache>(Pointer = true)]
[assembly: GoImplement<noopInformerMetricsProvider, InformerMetricsProvider>]
[assembly: GoImplement<noopMetric, CounterMetric>]
[assembly: GoImplement<noopMetric, GaugeMetric>]
[assembly: GoImplement<noopMetric, HistogramMetric>]
[assembly: GoImplement<noopMetric, SummaryMetric>]
[assembly: GoImplement<noopMetricsProvider, MetricsProvider>]
[assembly: GoImplement<noopTicker, go.k8s.io.utils.clock_package.Ticker>(Pointer = true)]
[assembly: GoImplement<processorListener, ResourceEventHandlerRegistration>(Pointer = true)]
[assembly: GoImplement<retryWithDeadlineImpl, RetryWithDeadline>(Pointer = true)]
[assembly: GoImplement<sharedIndexInformer, ResourceEventHandler>(Pointer = true)]
[assembly: GoImplement<sharedIndexInformer, SharedIndexInformer>(Pointer = true)]
[assembly: GoImplement<sharedIndexInformerDone, DoneChecker>(Pointer = true)]
[assembly: GoImplement<threadSafeMap, ThreadSafeStore>(Pointer = true)]
[assembly: GoImplement<tombstone, go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Object>(Pointer = true)]
[assembly: GoImplement<tombstone, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<typedResourceEventHandler<ж<go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape>, ResourceEventHandler>(Pointer = true)]
[assembly: GoImplement<watcherWrapper, WatcherWithContext>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(DeletedFinalStateUnknown))]
[assembly: GoFieldAccess(typeof(Delta))]
[assembly: GoFieldAccess(typeof(DeltaFIFO))]
[assembly: GoFieldAccess(typeof(FIFO))]
[assembly: GoFieldAccess(typeof(Heap))]
[assembly: GoFieldAccess(typeof(InformerName))]
[assembly: GoFieldAccess(typeof(RealFIFO))]
[assembly: GoFieldAccess(typeof(Reflector))]
[assembly: GoFieldAccess(typeof(TimestampedEntry))]
[assembly: GoFieldAccess(typeof(TransactionError))]
[assembly: GoFieldAccess(typeof(cache))]
[assembly: GoFieldAccess(typeof(controller))]
[assembly: GoFieldAccess(typeof(fifoMetrics))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListOptions))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.StatusDetails))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.pager_package.ListPager))]
[assembly: GoFieldAccess(typeof(heapData))]
[assembly: GoFieldAccess(typeof(heapItem))]
[assembly: GoFieldAccess(typeof(itemKeyValue))]
[assembly: GoFieldAccess(typeof(processorListener))]
[assembly: GoFieldAccess(typeof(sharedIndexInformer))]
[assembly: GoFieldAccess(typeof(sharedProcessor))]
[assembly: GoFieldAccess(typeof(storeIndex))]
[assembly: GoFieldAccess(typeof(storeMetrics))]
[assembly: GoFieldAccess(typeof(threadSafeMap))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/controller.go", "controller.cs", "AE68AqK4qIKoooKCgpSCAAoYgoKCgpSCpoKClJSUgoKWgqyCpqKCgoKUroKCgoKUgqSkgoKWlIKCACCyAcKIgoKUlIKKmoCCpKyiqKKuwoKUgoKYgpQACCKCgrqCgrqCggALFJSigriigriiggAJHIKCuoKCuoKCAAsUlKKCuKKCuKKCAAgegoKUqIKCgpS0tAAIDoKClAAJFsKClKjSgoKUtLQACBTCgpSsgoKUrIKClAAPcIKCgpSUAAImjpTcAAIoAAAQlO4AAhgAABCU7gACGAAAEpQABxCqAAAUgpSkgoKUgILWgoKUgoKUpICCgpSUgpTWgIKktIKClMYAAhgAABKCgoKCgoKCpoKUloKCpoCCuIKipriCkui4gpLGyIKEgoKolIKU9oKCnJSCqIKUlJaCqIKWgpaCgpSmAAISioKClJQADBCElL4AAhKiggAHFIKCgpSUgpTu", "174-177:1;194-196:2;928-930:1;937-939:2;947-949:3;981-984:1;985-993:2;1042-1048:1;1049-1052:2", "", "787=Sprintf/1/1/2;805=Sprintf/1/1/2", "96:17")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/delta_fifo.go", "delta_fifo.cs", "AFKUBIIABRCCgqYACxiClIKUgoKogoKemKKCgoKCmIKAgoKUpICCpKiCqqKCgqqCqIKogqiCqoKChIK8ooKCgoKoooKCgoIAAhCigoKUgoKCgoKGroKChrqqgoKClIKCgoKUrIKClqiygpaClKqCAAIQooKCAAIagoKCgoKCyoKClIKClIKagoKUgoKUqKKCggAFHqKCgoKIgqaUgoKCgoKClIKEgpSMgrikhgAGGqKCgpaCgqiCgoKUgoK6goKCmoKCloKmgoK4hIKCgpSCpoKCgoKCgpSCgsqCgoKmrKKClIKmgoKCpqaigoKCgoKCroKClIKmgpQAECyCgpSqgoKUrIKCgg==", "", "", "95=Background/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/event_handler_name.go", "event_handler_name.cs", "ABo0goSCuIKUlKS8goSUgoKmgoKUgpS4gqaugoKCgoKUgoKUlIKCgpSU6tiCpqaCgoKU", "27-32:1", "", "", "", "28:50,29:9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/expiration_cache.go", "expiration_cache.cs", "ACqEAaIACByCgoKUqqiCgoKClIKClKiCgqqigoKUgqqilIKCgoKmqIKogqiCqqKSgpSClJKqgqiigoKUgoKCrKKCgoKSgpSUgoKCqIKogqiC", "", "", "183=NewThreadSafeStore/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/expiration_cache_fakes.go", "expiration_cache_fakes.cs", "AF46goKCAAgWgoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/fake_custom_store.go", "fake_custom_store.cs", "ACJEloKClKiCgpSogoKUqIKClKiCgpSogoKUqIKClKiCgpSogoKUqIKCuoKClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/fifo.go", "fifo.cs", "ABs+AB3cAYKYooKCgoKYooKCqoKogqiCqIKsgoKCgryigoKUgoKCgoKUgoKogqyigoKUgoKCgoKoooKCAAISooKCgoiCppSCgoKChJSChJSCggADEKKCgoKClKaClIKCgqaCgoKUgpSqooKUgoKUgoKmgpSqgtyC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/heap.go", "heap.cs", "AC5+moKClIKClIKClKiYgoKCgoKogoKCgqiCgoKChJSCAAkoooKCgoKYooKClIKCgpSCgpSUgqyigoKClIKCgpSCgpSmggACEqKCgpSCgoKUgoKqgoKUqoKoooKClIKCgoKUqqKCgoiClJSCgqaoooKCgoKUqKKCgoKClKiigoKUqKKCgoKClKiigoKoggAHEII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/identity.go", "identity.cs", "ACRKAAs+goKmgpSEgpamgpTcggAIFKKCpoKUgoKCgpqmrqKCpoKcgqiWloKCgpaigpQACCyCgpSogqiCqoKCgoKUlII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/index.go", "index.cs", "ACl+goKCgpSClIKUAAUUgoKClAASNoKCgpQAAhCC", "64-76:1;131-133:1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/informer_metrics.go", "informer_metrics.cs", "ABY+ABVWgoK4goKUyoKCpqaCgpS4gqamgqaCpoI=", "75-77:1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/listers.go", "listers.cs", "ACZEgoKmgoKGgpSCgpSCptyCgqaCpoKOgoKCgpSCqKaCgoaClIKClIK4AA0sggAHELKClKaCpoKCgpSClAAIErKClKaCgoKUgpQ=", "141-143:1;169-171:1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/listwatch.go", "listwatch.cs", "AClggoKUAAgSggAKNoKClAAIEoIADiKCgpQADjKCroIAFWKCAAUUgoKUroKSgp6SgoKckoKekoKCnAAHFoaClKiGgpSsgoKUqIKClA==", "219-221:1;230-238:1;239-247:2;248-256:3;257-265:4", "", "100=ToListerWithContext/1/1/1,ToWatcherWithContext/1/1/2;120=DoesClientNotSupportWatchListSemantics/1/1/2;160=Namespace/1/1/1,Resource/1/1/2,VersionedParams/1/1/3,Background/1/1/4,Do/1/1/4,Get/2/2/5;166=Namespace/1/1/1,Resource/1/1/2,VersionedParams/1/1/3,Background/1/1/4,Watch/1/1/4;171=Namespace/1/1/1,Resource/1/1/2,VersionedParams/1/1/3,Do/1/1/4,Get/2/2/5;177=Namespace/1/1/1,Resource/1/1/2,VersionedParams/1/1/3,Watch/1/1/4")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/mutation_cache.go", "mutation_cache.cs", "AEDcAYK6gpSCpgAKGIIAEjSigpSCgpSChpSCgpaCpoKCAAEWqqKCgoKUgoKUgoKCgoKClIKUgpS4goSCgoKUgpSClIKCgpSCgpSCyqyCgoKUgoKUgoKUAAIQooKUgoSCpoKCgoKClIKGlIKG3IKcooKEgqaClIKIgriYooKCpoKEgqaClIKCgoIAARqElAAEENyClM6CgoKUgoKUqoKChJSChKaClIKmAAccgpSCgqaUgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKC", "", "", "77=NewLRUExpireCache/1/1/3;292=GetUID/1/2/1,GetUID/2/2/1;300=GetNamespace/1/1/1,GetName/1/1/2,GetUID/1/1/3,GetResourceVersion/1/1/4")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/mutation_detector.go", "mutation_detector.cs", "ACNGggAHGoKCloLalAAUSKSCgoKCgoKmlLQABxCigpSAgpSCgqSUooKYgoKClIKCgpKmgoKSuIKCgoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/object-names.go", "object-names.cs", "ABw8gqiCrIKClKiCgoKCqIKogg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/reflector.go", "reflector.cs", "AEZ0ADDmAYKmggAOSqKa6LTcsoKCqoKqggARYIKCgqaCgoKClIK6poKCAAkSAA0cgqaCgpSClIKmgqaCgqimpoKCppSCgqaCgqamgoKCpoKCpqqegtyigoaCgpSUrJqChJyCAAIQgqyigoKCgpSCgriCgoSUgqiEuIKCgriCrKKCkoKUguaUgoKCgqaCuoKCiIKSgpSilAACEKKCgoKCgoK4hKjaloKCggAEFIamgoKAgoLEpMa4AAEYgoKCzoKCgoKatILEpNaCtMbOooKUgpKCgoKCgrKSgqqGlAAGJLaCgo6UgpKmgoLEpOiSggACGoKmgoKClIKCgoKUgoKUgoKCAAIsooKCgoKCiJKCgpKUioKUpoKCgoKmgpKCpNiCgoiC7pSCgoKUlJSCuIKCgpSClJSCqoKalJKUgpSogoKClK4AABqCvgAAGoKUAAYYAAIcgoKCgoKCgoKCuIKC1KSkgpSClIKCgqaCooKqgoKUgoKClIKkgoLGgoKCzIKCgsiCgpaCgoLYtoKCgoKCgpS06IKClIKqooKCpqKCgoKeooKUiJSGlKiigoKGlKqigoKClIqmgoKegpSCgpSEgrqCpqqMgpQADDSCpoKCgoKUygAJFIKmgoIAAxCCgpSCpIKUgpSmypQABRSCuM6CgoKUgqbGgoKCpg==", "428-433:1;448-448:1;477-481:1;517-519:1;546-549:1;550-552:2;566-570:1;621-638:2;685-736:1;686-690:1.1;693-695:1.2;814-829:1;871-875:2;993-997:1", "", "216=Ceil/1/1/3;226=ToListerWatcherWithContext/1/1/6,DelayWithReset/1/1/8,TypeOf/1/1/11;457=LastSyncResourceVersion/1/1/1;683=To/1/1/3;1000=NewTicker/1/1/1;1055=WithKind/1/2/1,WithKind/2/2/2", "", "350:72,351:9,387:60,388:9,417:64,418:9,436:54,437:9,557:59,558:13,770:50,771:9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/reflector_data_consistency_detector.go", "reflector_data_consistency_detector.cs", "ABxIsoKY")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/reflector_metrics.go", "reflector_metrics.cs", "AClmgoKCAA8kgoKCgoKCgoL2AAQQgoI=", "92-94:1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/retry_with_deadline.go", "retry_with_deadline.cs", "ACZMggAJFIKCpoKCgqaClLiCgqaCpoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/shared_informer.go", "shared_informer.cs", "AGf8BKIACA7Cgsa0pKaipqIACBKUoqaipqKSgoKUgpTuooKClIKClKaCgoKUgoKUpoKCgqiogqqCAAgqgpSClAAgbqKUgoKmggACFqKClIKCpoKsoqSCgqamgqYAByKigoKCgoIAAhKCioKitLqktOqChIKCgqimlIKCpoIAByqCpKQACDKCgqaCgoKmlAAcmgGmpoKmgqaCgqYAECKCgriigpSCpoKmooKUgqaCpoKmooKUgoKmkoKUpAAPIoKCgpqCgoKWgoKC6siCgoKCgoKUooKCpoKkpLiCAAgUgqaCpqKClIKUpoKmgqaigpSCpqaCpoKmgoKUgoKUgoKUyqKmooKUgqaCgoKCgqaCgpSagsqUgoIAAhCClIIAABKogqamooKUgpSmooKCqIaCqIKcgoa8gqiGqKKCgqaigpyCggAGEoKClIKUlAALJqKClIKmgoK4pqKClIKmlIaCpqaigpSCgoKEgoSmlIKUpqaigpyCpoKWtvrMooKCgpaCgoKCgpSCgoKUgoKCqpaWlIKYooKUgoKGgpSCgqamooKUgpSUABOEAYKqgqaCpoKCAA4elKaCgpSmooKClIKCgraCgoKUxoKUhIKUguyijoKChJSUgoKCgqi2lLSCgsbEtIKUlIK2AAcQooKUgqamooKUgpSigpSC", "405-407:1;540-547:1;592-607:1;808-810:1;850-876:1;864-866:1.1;867-869:1.2;889-897:2;899-903:3;1267-1282:1;1492-1519:1", "", "243=WithStoreMetrics/1/1/1,NewIndexer/1/1/1,Sprintf/1/1/10,NewCacheMutationDetector/1/1/10;540=Invoke/1/1/26;934=Invoke/1/1/15;1031=Name/1/1/9,Sprintf/1/1/9,NewSingleFileTracker/1/1/9,NewRingGrowing/1/1/10;1106=Invoke/1/1/27", "532:17,1061:17,1062:17,1063:17,1100:17,1109:25", "589:73,590:9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/store.go", "store.cs", "AD7WAQAHEIIACh6CqIIABCKCgpSCgpSqgoKClKiCgpQAAhCCgpampgAKJpSigoLegoKCgoKCgoKUgpSCgtyogoKClIKCgqaCqIKCgpSCgoKmgqiCgoKUgqqCqoKmgqaCqIKqgqyCqIKqgqaCqqKCgpSqsoKsgoKigoKmgoKCppSCqIKqgoK4gpKCgpS6oqaClIKClIKooqaClIKClII=", "397-399:1;403-409:1", "", "147=New/1/1/3")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/the_real_fifo.go", "the_real_fifo.cs", "ADOsAQAjwAGCgpiigoKCgpiCgIKClKSAgqSAgqSqooKCqoKogqiCqIKsgoKEgrqmgoIAAhqCgoKCgoLKuIKUqKaCgoKCgpSUpri4gpSmoriClKqigpSCgpSoooKUgoKUrKKClIKClKiigoIAAhiigpSIgqamgoSCiIKCggADEoKCyoKUgpSCpJaYrKiCgpSCgqK4AAciooKUiIKmpoKCgoKEloKClIKChJaUgoyClISUgpSIgoKCAAMSgoLcgpSClIKklIKYqqKClIKUuIKuooKUgoKUAAMQgqaCgoKmrAAAFoKCgoKUpoKCgoKCpoKUroKCrISCqJS4grqCgoKUgqaCgoKCgoKUuIK6goK4qqSClIKmgqaCgoKClKaCioKmgoKCgoKCpoKCuKiCroIABhKCgqaGgqaClIKWgrgADh6ClICCpICCpIKC", "413-418:1;444-447:2;504-508:1;544-549:2;576-578:3;580-582:4;613-615:1;616-618:2", "", "627=Background/1/1/1,newFIFOMetrics/1/1/13", "", "291:51,292:9,390:56,391:9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/thread_safe_store.go", "thread_safe_store.cs", "AEiuAYKSAAgYgqaCgoKmgoKUlIKGmIKCgsqmgoKCpoKmgoKCgpSmgoKUgqaClAACEIKCgoaUgoKCgqamgoKCgqamgoKCpoSmgpSCAAMSgoK4goKCgpSmgoKClIiCAA4ksoKUgoKCgoKmpIKktLTGgoKCppSCpoKmooKCgoKCgoKCppSCgoKmgqaigoKCgoKUgoKCgoKCppSCgoK4ooKCgpaigoKCgpSqooKCgoKUpqKCgoKUgoKCgoKWgoKUlLKCgpSCqqKClIKCpoKClKikgpSCgqiigoKClIKCgoKUlqKClIKClIKCpqqigpSCgpSmooKUpoKmooKUgqiCgrimhKai7oKUgpSmgoKYgpQ=", "88-90:1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/cache/undelta_store.go", "undelta_store.cs", "ADVAAAEagoKUgqiCgpSCqIKClIKugoKUgqiC", "", "", "89=NewStore/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools;

using global::go.k8s.io.apimachinery.pkg.apis.meta;
using static global::go.k8s.io.client_go.tools.cache_package;
using context = global::go.context_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using logr = global::go.github.com.go_logr.logr_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using time = global::go.time_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using ꓸꓸꓸHandlerOptions = variadic<cache_package.HandlerOptions>;
using ꓸꓸꓸThreadSafeStoreTransaction = variadic<cache_package.ThreadSafeStoreTransaction>;
using ꓸꓸꓸTransaction = variadic<cache_package.Transaction>;

[GoPackage("cache", ImportPath = "k8s.io/client-go/tools/cache")]
public static partial class cache_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface ShutDownEventHandler_type {}
    [GoLocalName("result")] internal partial struct WaitFor_result {}
    internal partial struct addNotification {}
    internal partial struct cacheObj {}
    [GoBoxViews] internal partial struct controller {}
    internal partial struct defaultCacheMutationDetector {}
    internal partial struct deleteNotification {}
    internal partial struct dummyController {}
    internal partial struct dummyMutationDetector {}
    internal partial struct etcdObjectVersioner {}
    internal partial struct fakeThreadSafeMap {}
    internal partial struct fifoMetrics {}
    internal partial struct genericLister {}
    internal partial struct genericNamespaceLister {}
    internal partial struct heapData {}
    internal partial struct heapItem {}
    [GoBoxViews] internal partial struct informerNameRegistryᴛ1 {}
    internal partial struct initialEventsEndBookmarkTicker {}
    internal partial struct itemKeyValue {}
    internal partial struct listWatcherWithWatchListSemanticsWrapper {}
    internal partial struct listerWatcherWrapper {}
    internal partial struct listerWrapper {}
    [GoBoxViews] internal partial struct metricsFactoryᴛ1 {}
    internal partial struct mutationCache {}
    internal partial struct noopInformerMetricsProvider {}
    internal partial struct noopMetric {}
    internal partial struct noopMetricsProvider {}
    internal partial struct noopTicker {}
    [GoLocalName("replacement")] internal partial struct processReplacedAllInfo_replacement {}
    internal partial struct processorListener {}
    internal partial struct retryWithDeadlineImpl {}
    [GoBoxViews] internal partial struct sharedIndexInformer {}
    internal partial struct sharedIndexInformerDone {}
    [GoBoxViews] internal partial struct sharedProcessor {}
    internal partial struct storeIndex {}
    internal partial struct storeMetrics {}
    internal partial struct tombstone {}
    internal partial struct typedIndexer<T> {}
    [GoTypeArgs("T")] internal partial struct typedResourceEventHandler<T, TΔObject> {}
    [GoTypeArgs("T")] internal partial struct typedSharedIndexInformer<T, TΔObject> {}
    internal partial struct updateNotification {}
    internal partial struct watcherWrapper {}
    public partial interface Controller {}
    public partial interface CounterMetric {}
    public partial interface DoneChecker {}
    public partial interface ExpirationPolicy {}
    public partial interface GaugeMetric {}
    public partial interface GenericLister {}
    public partial interface GenericNamespaceLister {}
    public partial interface Getter {}
    public partial interface HistogramMetric {}
    public partial interface Indexer {}
    public partial interface InformerMetricsProvider {}
    public partial interface KeyGetter {}
    public partial interface KeyLister {}
    public partial interface KeyListerGetter {}
    public partial interface Lister {}
    public partial interface ListerWatcher {}
    public partial interface ListerWatcherWithContext {}
    public partial interface ListerWithContext {}
    public partial interface MetricsProvider {}
    public partial interface MutationCache {}
    public partial interface MutationDetector {}
    public partial interface Object {}
    public partial interface Queue {}
    public partial interface QueueWithBatch {}
    public partial interface ReflectorBookmarkStore {}
    public partial interface ReflectorStore {}
    public partial interface ResourceEventHandler {}
    public partial interface ResourceEventHandlerRegistration {}
    public partial interface ResourceVersionComparator {}
    public partial interface ResourceVersionUpdater {}
    public partial interface RetryWithDeadline {}
    public partial interface SharedIndexInformer {}
    public partial interface SharedInformer {}
    public partial interface Store {}
    public partial interface SummaryMetric {}
    public partial interface ThreadSafeStore {}
    public partial interface ThreadSafeStoreWithTransaction {}
    public partial interface TransactionStore {}
    public partial interface TransformingStore {}
    public partial interface TypedIndexer<T> {}
    public partial interface TypedResourceEventHandler<T, TΔObject> {}
    public partial interface TypedSharedIndexInformer<T, TΔObject> {}
    public partial interface Watcher {}
    public partial interface WatcherWithContext {}
    public partial struct BookmarkInfo {}
    public partial struct Config {}
    public partial struct DeletedFinalStateUnknown {}
    [GoTypeArgs("T")] [GoValueClone("OptionalObj")] public partial struct DeletedObject<T, TΔObject> {}
    public partial struct Delta {}
    [GoBoxViews] public partial struct DeltaFIFO {}
    public partial struct DeltaFIFOOptions {}
    public partial struct DeltaType {}
    public partial struct Deltas {}
    public partial struct ExpirationCache {}
    public partial struct ExplicitKey {}
    [GoBoxViews] public partial struct FIFO {}
    public partial struct FakeCustomStore {}
    public partial struct FakeExpirationPolicy {}
    public partial struct FilteringResourceEventHandler {}
    public partial struct HandlerOptions {}
    [GoBoxViews] public partial struct Heap {}
    public partial struct Indexers {}
    public partial struct Indices {}
    [GoBoxViews] public partial struct InformerName {}
    public partial struct InformerNameAndResource {}
    public partial struct InformerOptions {}
    public partial struct KeyError {}
    public partial struct ListWatch {}
    public partial struct MutationCacheOptions {}
    public partial struct ObjectName {}
    [GoBoxViews] public partial struct RealFIFO {}
    public partial struct RealFIFOOptions {}
    [GoBoxViews] public partial struct Reflector {}
    public partial struct ReflectorOptions {}
    public partial struct ReplacedAllInfo {}
    public partial struct ResourceEventHandlerDetailedFuncs {}
    public partial struct ResourceEventHandlerFuncs {}
    public partial struct SharedIndexInformerOptions {}
    public partial struct SyncAllInfo {}
    public partial struct SyncResult {}
    public partial struct TTLPolicy {}
    public partial struct ThreadSafeStoreTransaction {}
    public partial struct TimestampedEntry {}
    public partial struct Transaction {}
    public partial struct TransactionError {}
    public partial struct TransactionType {}
    [GoTypeArgs("T")] public partial struct TypedFilteringResourceEventHandler<T, TΔObject> {}
    public partial struct TypedIndexers<T> {}
    [GoTypeArgs("T")] public partial struct TypedResourceEventHandlerDetailedFuncs<T, TΔObject> {}
    [GoTypeArgs("T")] public partial struct TypedResourceEventHandlerFuncs<T, TΔObject> {}
    public partial struct UndeltaStore {}
    public partial struct VeryShortWatchError {}
    public partial struct cache {}
    public partial struct index {}
    [GoBoxViews] public partial struct threadSafeMap {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontainerꓸheap() => builtin.initPackage(typeof(container.heap_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.fields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸdiff() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.diff_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnaming() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.naming_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnet() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.net_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwait() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.wait_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸfeatures() => builtin.initPackage(typeof(global::go.k8s.io.client_go.features_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcacheꓸsynctrack() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache.synctrack_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸpager() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.pager_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸconsistencydetector() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.consistencydetector_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸwatchlist() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.watchlist_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸbuffer() => builtin.initPackage(typeof(global::go.k8s.io.utils.buffer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(global::go.k8s.io.utils.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸptr() => builtin.initPackage(typeof(global::go.k8s.io.utils.ptr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸtrace() => builtin.initPackage(typeof(global::go.k8s.io.utils.trace_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(global::go.math.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸslices() => builtin.initPackage(typeof(slices_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(global::go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>

    // A generic declaration under a non-self method-set constraint can take a SHAPE WITNESS: its type
    // parameter stays the Go type itself, and a method call through it goes through a witness struct.
    // Each constraint's witness interface, its generic witness for a type that implements it in C#, and
    // one witness per (pointer, constraint) pair are declared once here, so every use names the same type.

    // <ShapeWitnesses>
    public interface ObjectΔshape<T> { static abstract @string GetName(T self); static abstract @string GetNamespace(T self); }
    public interface runtimeꓸObjectΔshape<T> { static abstract global::go.k8s.io.apimachinery.pkg.runtime_package.Object DeepCopyObject(T self); static abstract global::go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind GetObjectKind(T self); }
    public readonly partial struct ObjectΔshapeDyn<T> : ObjectΔshape<T> { static global::System.Func<T, @string> ᴛGetName; public static @string GetName(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetName, typeof(T), "GetName")(self); static global::System.Func<T, @string> ᴛGetNamespace; public static @string GetNamespace(T self) => global::go.golib.GoShapeWitness.Bind(ref ᴛGetNamespace, typeof(T), "GetNamespace")(self); }
    public readonly partial struct ObjectΔshapeOf<T> : ObjectΔshape<T> where T : Object { public static @string GetName(T self) => self.GetName(); public static @string GetNamespace(T self) => self.GetNamespace(); }
    public readonly partial struct runtimeꓸObjectΔshapeOf<T> : runtimeꓸObjectΔshape<T> where T : global::go.k8s.io.apimachinery.pkg.runtime_package.Object { public static global::go.k8s.io.apimachinery.pkg.runtime_package.Object DeepCopyObject(T self) => self.DeepCopyObject(); public static global::go.k8s.io.apimachinery.pkg.runtime.schema_package.ObjectKind GetObjectKind(T self) => self.GetObjectKind(); }
    public readonly partial struct v1ꓸObjectMetaжObjectΔshape : ObjectΔshape<ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta>> { public static @string GetName(ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta> self) => self.GetName(); public static @string GetNamespace(ж<global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta> self) => self.GetNamespace(); }
    // </ShapeWitnesses>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(cache_package.DeletedObject<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛDeletedObject;
[GoMethodHost(typeof(cache_package.DeltaFIFO)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛDeltaFIFO;
[GoMethodHost(typeof(cache_package.Deltas)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛDeltas;
[GoMethodHost(typeof(cache_package.ExpirationCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛExpirationCache;
[GoMethodHost(typeof(cache_package.FIFO)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛFIFO;
[GoMethodHost(typeof(cache_package.FakeCustomStore)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛFakeCustomStore;
[GoMethodHost(typeof(cache_package.FakeExpirationPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛFakeExpirationPolicy;
[GoMethodHost(typeof(cache_package.FilteringResourceEventHandler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛFilteringResourceEventHandler;
[GoMethodHost(typeof(cache_package.Heap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛHeap;
[GoMethodHost(typeof(cache_package.InformerName)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛInformerName;
[GoMethodHost(typeof(cache_package.InformerNameAndResource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛInformerNameAndResource;
[GoMethodHost(typeof(cache_package.KeyError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛKeyError;
[GoMethodHost(typeof(cache_package.ListWatch)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛListWatch;
[GoMethodHost(typeof(cache_package.ObjectName)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛObjectName;
[GoMethodHost(typeof(cache_package.RealFIFO)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛRealFIFO;
[GoMethodHost(typeof(cache_package.Reflector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛReflector;
[GoMethodHost(typeof(cache_package.ResourceEventHandlerDetailedFuncs)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛResourceEventHandlerDetailedFuncs;
[GoMethodHost(typeof(cache_package.ResourceEventHandlerFuncs)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛResourceEventHandlerFuncs;
[GoMethodHost(typeof(cache_package.SyncResult)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛSyncResult;
[GoMethodHost(typeof(cache_package.TTLPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛTTLPolicy;
[GoMethodHost(typeof(cache_package.TransactionError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛTransactionError;
[GoMethodHost(typeof(cache_package.TypedFilteringResourceEventHandler<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛTypedFilteringResourceEventHandler;
[GoMethodHost(typeof(cache_package.TypedResourceEventHandlerDetailedFuncs<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛTypedResourceEventHandlerDetailedFuncs;
[GoMethodHost(typeof(cache_package.TypedResourceEventHandlerFuncs<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛTypedResourceEventHandlerFuncs;
[GoMethodHost(typeof(cache_package.UndeltaStore)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛUndeltaStore;
[GoMethodHost(typeof(cache_package.VeryShortWatchError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛVeryShortWatchError;
[GoMethodHost(typeof(cache_package.cache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛcache;
[GoMethodHost(typeof(cache_package.controller)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛcontroller;
[GoMethodHost(typeof(cache_package.defaultCacheMutationDetector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛdefaultCacheMutationDetector;
[GoMethodHost(typeof(cache_package.dummyController)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛdummyController;
[GoMethodHost(typeof(cache_package.dummyMutationDetector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛdummyMutationDetector;
[GoMethodHost(typeof(cache_package.etcdObjectVersioner)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛetcdObjectVersioner;
[GoMethodHost(typeof(cache_package.fakeThreadSafeMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛfakeThreadSafeMap;
[GoMethodHost(typeof(cache_package.genericLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛgenericLister;
[GoMethodHost(typeof(cache_package.genericNamespaceLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛgenericNamespaceLister;
[GoMethodHost(typeof(cache_package.heapData)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛheapData;
[GoMethodHost(typeof(cache_package.initialEventsEndBookmarkTicker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛinitialEventsEndBookmarkTicker;
[GoMethodHost(typeof(cache_package.listWatcherWithWatchListSemanticsWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛlistWatcherWithWatchListSemanticsWrapper;
[GoMethodHost(typeof(cache_package.listerWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛlisterWrapper;
[GoMethodHost(typeof(cache_package.mutationCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛmutationCache;
[GoMethodHost(typeof(cache_package.noopInformerMetricsProvider)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛnoopInformerMetricsProvider;
[GoMethodHost(typeof(cache_package.noopMetric)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛnoopMetric;
[GoMethodHost(typeof(cache_package.noopMetricsProvider)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛnoopMetricsProvider;
[GoMethodHost(typeof(cache_package.noopTicker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛnoopTicker;
[GoMethodHost(typeof(cache_package.processorListener)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛprocessorListener;
[GoMethodHost(typeof(cache_package.retryWithDeadlineImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛretryWithDeadlineImpl;
[GoMethodHost(typeof(cache_package.sharedIndexInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛsharedIndexInformer;
[GoMethodHost(typeof(cache_package.sharedIndexInformerDone)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛsharedIndexInformerDone;
[GoMethodHost(typeof(cache_package.sharedProcessor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛsharedProcessor;
[GoMethodHost(typeof(cache_package.storeIndex)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛstoreIndex;
[GoMethodHost(typeof(cache_package.threadSafeMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛthreadSafeMap;
[GoMethodHost(typeof(cache_package.tombstone)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛtombstone;
[GoMethodHost(typeof(cache_package.typedIndexer<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛtypedIndexer;
[GoMethodHost(typeof(cache_package.typedResourceEventHandler<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛtypedResourceEventHandler;
[GoMethodHost(typeof(cache_package.typedSharedIndexInformer<,>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛtypedSharedIndexInformer;
[GoMethodHost(typeof(cache_package.watcherWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class cacheᴛwatcherWrapper;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class cacheᴛDeletedObject {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ObjectName GetObjectName<T, TΔObject>(this DeletedObject<T, TΔObject> d) where TΔObject : struct, ObjectΔshape<T> => cache_package.GetObjectName⁔<T, TΔObject>(d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetName<T, TΔObject>(this DeletedObject<T, TΔObject> d) where TΔObject : struct, ObjectΔshape<T> => cache_package.GetName⁔<T, TΔObject>(d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetNamespace<T, TΔObject>(this DeletedObject<T, TΔObject> d) where TΔObject : struct, ObjectΔshape<T> => cache_package.GetNamespace⁔<T, TΔObject>(d);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string GetKey<T, TΔObject>(this DeletedObject<T, TΔObject> d) where TΔObject : struct, ObjectΔshape<T> => cache_package.GetKey⁔<T, TΔObject>(d);
}
partial class cacheᴛDeltaFIFO {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Close(this ж<DeltaFIFO> Ꮡf) => cache_package.Close⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (@string, error) KeyOf(this ref DeltaFIFO f, any obj) => cache_package.KeyOf⁔(ref f, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static TransformFunc Transformer(this ref DeltaFIFO f) => cache_package.Transformer⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasSynced(this ж<DeltaFIFO> Ꮡf) => cache_package.HasSynced⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DoneChecker HasSyncedChecker(this ж<DeltaFIFO> Ꮡf) => cache_package.HasSyncedChecker⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this ref DeltaFIFO f) => cache_package.Name⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<EmptyStruct> Done(this ref DeltaFIFO f) => cache_package.Done⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasSynced_locked(this ref DeltaFIFO f) => cache_package.hasSynced_locked⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkSynced_locked(this ref DeltaFIFO f) => cache_package.checkSynced_locked⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Add(this ж<DeltaFIFO> Ꮡf, any obj) => cache_package.Add⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Update(this ж<DeltaFIFO> Ꮡf, any obj) => cache_package.Update⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Delete(this ж<DeltaFIFO> Ꮡf, any obj) => cache_package.Delete⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error queueActionLocked(this ж<DeltaFIFO> Ꮡf, DeltaType actionType, any obj) => cache_package.queueActionLocked⁔(Ꮡf, actionType, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error queueActionInternalLocked(this ж<DeltaFIFO> Ꮡf, DeltaType actionType, DeltaType internalActionType, any obj) => cache_package.queueActionInternalLocked⁔(Ꮡf, actionType, internalActionType, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsClosed(this ж<DeltaFIFO> Ꮡf) => cache_package.IsClosed⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, error) Pop(this ж<DeltaFIFO> Ꮡf, PopProcessFunc process) => cache_package.Pop⁔(Ꮡf, process);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Replace(this ж<DeltaFIFO> Ꮡf, slice<any> list, @string _) => cache_package.Replace⁔(Ꮡf, list, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Resync(this ж<DeltaFIFO> Ꮡf) => cache_package.Resync⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error syncKeyLocked(this ж<DeltaFIFO> Ꮡf, @string key) => cache_package.syncKeyLocked⁔(Ꮡf, key);
}
partial class cacheᴛDeltas {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Delta> Oldest(this Deltas d) => cache_package.Oldest⁔(d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Delta> Newest(this Deltas d) => cache_package.Newest⁔(d);
}
partial class cacheᴛExpirationCache {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<TimestampedEntry>, bool) getTimestampedEntry(this ref ExpirationCache c, @string key) => cache_package.getTimestampedEntry⁔(ref c, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, bool) getOrExpire(this ж<ExpirationCache> Ꮡc, @string key) => cache_package.getOrExpire⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, bool, error) GetByKey(this ж<ExpirationCache> Ꮡc, @string key) => cache_package.GetByKey⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (any, bool, error) Get(this ж<ExpirationCache> Ꮡc, any obj) => cache_package.Get⁔(Ꮡc, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<any> List(this ж<ExpirationCache> Ꮡc) => cache_package.List⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string LastStoreSyncResourceVersion(this ref ExpirationCache c) => cache_package.LastStoreSyncResourceVersion⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Bookmark(this ref ExpirationCache c, @string rv) => cache_package.Bookmark⁔(ref c, rv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<@string> ListKeys(this ref ExpirationCache c) => cache_package.ListKeys⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Add(this ж<ExpirationCache> Ꮡc, any obj) => cache_package.Add⁔(Ꮡc, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Update(this ж<ExpirationCache> Ꮡc, any obj) => cache_package.Update⁔(Ꮡc, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Delete(this ж<ExpirationCache> Ꮡc, any obj) => cache_package.Delete⁔(Ꮡc, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Replace(this ж<ExpirationCache> Ꮡc, slice<any> list, @string resourceVersion) => cache_package.Replace⁔(Ꮡc, list, resourceVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Resync(this ref ExpirationCache c) => cache_package.Resync⁔(ref c);
}
partial class cacheᴛFIFO {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Close(this ж<FIFO> Ꮡf) => cache_package.Close⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasSynced(this ж<FIFO> Ꮡf) => cache_package.HasSynced⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DoneChecker HasSyncedChecker(this ж<FIFO> Ꮡf) => cache_package.HasSyncedChecker⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this ref FIFO f) => cache_package.Name⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<EmptyStruct> Done(this ref FIFO f) => cache_package.Done⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasSynced_locked(this ref FIFO f) => cache_package.hasSynced_locked⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkSynced(this ref FIFO f) => cache_package.checkSynced⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Add(this ж<FIFO> Ꮡf, any obj) => cache_package.Add⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Update(this ж<FIFO> Ꮡf, any obj) => cache_package.Update⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Delete(this ж<FIFO> Ꮡf, any obj) => cache_package.Delete⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsClosed(this ж<FIFO> Ꮡf) => cache_package.IsClosed⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, error) Pop(this ж<FIFO> Ꮡf, PopProcessFunc process) => cache_package.Pop⁔(Ꮡf, process);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Replace(this ж<FIFO> Ꮡf, slice<any> list, @string resourceVersion) => cache_package.Replace⁔(Ꮡf, list, resourceVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Resync(this ж<FIFO> Ꮡf) => cache_package.Resync⁔(Ꮡf);
}
partial class cacheᴛFakeCustomStore {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Add(this ref FakeCustomStore f, any obj) => cache_package.Add⁔(ref f, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Update(this ref FakeCustomStore f, any obj) => cache_package.Update⁔(ref f, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Delete(this ref FakeCustomStore f, any obj) => cache_package.Delete⁔(ref f, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<any> List(this ref FakeCustomStore f) => cache_package.List⁔(ref f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<@string> ListKeys(this ref FakeCustomStore f) => cache_package.ListKeys⁔(ref f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (any item, bool exists, error err) Get(this ref FakeCustomStore f, any obj) => cache_package.Get⁔(ref f, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (any item, bool exists, error err) GetByKey(this ref FakeCustomStore f, @string key) => cache_package.GetByKey⁔(ref f, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Replace(this ref FakeCustomStore f, slice<any> list, @string resourceVersion) => cache_package.Replace⁔(ref f, list, resourceVersion);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Resync(this ref FakeCustomStore f) => cache_package.Resync⁔(ref f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Bookmark(this ref FakeCustomStore f, @string rv) => cache_package.Bookmark⁔(ref f, rv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string LastStoreSyncResourceVersion(this ref FakeCustomStore f) => cache_package.LastStoreSyncResourceVersion⁔(ref f);
}
partial class cacheᴛFakeExpirationPolicy {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool IsExpired(this ref FakeExpirationPolicy p, ж<TimestampedEntry> Ꮡobj) => cache_package.IsExpired⁔(ref p, Ꮡobj);
}
partial class cacheᴛFilteringResourceEventHandler {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnAdd(this FilteringResourceEventHandler r, any obj, bool isInInitialList) => cache_package.OnAdd⁔(r, obj, isInInitialList);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void OnUpdate(this FilteringResourceEventHandler r, any oldObj, any newObj) => cache_package.OnUpdate⁔(r, oldObj, newObj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnDelete(this FilteringResourceEventHandler r, any obj) => cache_package.OnDelete⁔(r, obj);
}
partial class cacheᴛHeap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Close(this ж<Heap> Ꮡh) => cache_package.Close⁔(Ꮡh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Add(this ж<Heap> Ꮡh, any obj) => cache_package.Add⁔(Ꮡh, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error BulkAdd(this ж<Heap> Ꮡh, slice<any> list) => cache_package.BulkAdd⁔(Ꮡh, list);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AddIfNotPresent(this ж<Heap> Ꮡh, any obj) => cache_package.AddIfNotPresent⁔(Ꮡh, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addIfNotPresentLocked(this ref Heap h, @string key, any obj) => cache_package.addIfNotPresentLocked⁔(ref h, key, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Update(this ж<Heap> Ꮡh, any obj) => cache_package.Update⁔(Ꮡh, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Delete(this ж<Heap> Ꮡh, any obj) => cache_package.Delete⁔(Ꮡh, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, error) Pop(this ж<Heap> Ꮡh) => cache_package.Pop⁔(Ꮡh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<any> List(this ж<Heap> Ꮡh) => cache_package.List⁔(Ꮡh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ListKeys(this ж<Heap> Ꮡh) => cache_package.ListKeys⁔(Ꮡh);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (any, bool, error) Get(this ж<Heap> Ꮡh, any obj) => cache_package.Get⁔(Ꮡh, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, bool, error) GetByKey(this ж<Heap> Ꮡh, @string key) => cache_package.GetByKey⁔(Ꮡh, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsClosed(this ж<Heap> Ꮡh) => cache_package.IsClosed⁔(Ꮡh);
}
partial class cacheᴛInformerName {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static InformerNameAndResource WithResource(this ж<InformerName> Ꮡn, schema.GroupVersionResource gvr) => cache_package.WithResource⁔(Ꮡn, gvr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Release(this ж<InformerName> Ꮡn) => cache_package.Release⁔(Ꮡn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this ж<InformerName> Ꮡn) => cache_package.Name⁔(Ꮡn);
}
partial class cacheᴛInformerNameAndResource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Reserved(this InformerNameAndResource n) => cache_package.Reserved⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this InformerNameAndResource n) => cache_package.Name⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersionResource GroupVersionResource(this InformerNameAndResource n) => cache_package.GroupVersionResource⁔(n);
}
partial class cacheᴛKeyError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this KeyError k) => cache_package.Error⁔(k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unwrap(this KeyError k) => cache_package.Unwrap⁔(k);
}
partial class cacheᴛListWatch {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (global::go.k8s.io.apimachinery.pkg.runtime_package.Object, error) List(this ref ListWatch lw, metav1.ListOptions options) => cache_package.List⁔(ref lw, options);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (global::go.k8s.io.apimachinery.pkg.runtime_package.Object, error) ListWithContext(this ref ListWatch lw, context.Context ctx, metav1.ListOptions options) => cache_package.ListWithContext⁔(ref lw, ctx, options);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (watch.Interface, error) Watch(this ref ListWatch lw, metav1.ListOptions options) => cache_package.Watch⁔(ref lw, options);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (watch.Interface, error) WatchWithContext(this ref ListWatch lw, context.Context ctx, metav1.ListOptions options) => cache_package.WatchWithContext⁔(ref lw, ctx, options);
}
partial class cacheᴛObjectName {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (@string @namespace, @string name) Parts(this ObjectName objName) => cache_package.Parts⁔(objName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ObjectName objName) => cache_package.String⁔(objName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static types.NamespacedName AsNamespacedName(this ObjectName objName) => cache_package.AsNamespacedName⁔(objName);
}
partial class cacheᴛRealFIFO {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Close(this ж<RealFIFO> Ꮡf) => cache_package.Close⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (@string, error) keyOf(this ref RealFIFO f, any obj) => cache_package.keyOf⁔(ref f, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasSynced(this ж<RealFIFO> Ꮡf) => cache_package.HasSynced⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DoneChecker HasSyncedChecker(this ж<RealFIFO> Ꮡf) => cache_package.HasSyncedChecker⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this ref RealFIFO f) => cache_package.Name⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<EmptyStruct> Done(this ref RealFIFO f) => cache_package.Done⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool hasSynced_locked(this ref RealFIFO f) => cache_package.hasSynced_locked⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void checkSynced_locked(this ref RealFIFO f) => cache_package.checkSynced_locked⁔(ref f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error addToItems_locked(this ж<RealFIFO> Ꮡf, DeltaType deltaActionType, bool skipTransform, any obj) => cache_package.addToItems_locked⁔(Ꮡf, deltaActionType, skipTransform, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error addReplaceToItemsLocked(this ж<RealFIFO> Ꮡf, slice<any> objs, @string resourceVersion) => cache_package.addReplaceToItemsLocked⁔(Ꮡf, objs, resourceVersion);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error addResyncToItemsLocked(this ж<RealFIFO> Ꮡf) => cache_package.addResyncToItemsLocked⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Add(this ж<RealFIFO> Ꮡf, any obj) => cache_package.Add⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Update(this ж<RealFIFO> Ꮡf, any obj) => cache_package.Update⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Delete(this ж<RealFIFO> Ꮡf, any obj) => cache_package.Delete⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsClosed(this ж<RealFIFO> Ꮡf) => cache_package.IsClosed⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, error) Pop(this ж<RealFIFO> Ꮡf, PopProcessFunc process) => cache_package.Pop⁔(Ꮡf, process);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error whileProcessing_locked(this ж<RealFIFO> Ꮡf, Func<error> process) => cache_package.whileProcessing_locked⁔(Ꮡf, process);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error PopBatch(this ж<RealFIFO> Ꮡf, ProcessBatchFunc processBatch, PopProcessFunc processSingle) => cache_package.PopBatch⁔(Ꮡf, processBatch, processSingle);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Bookmark(this ж<RealFIFO> Ꮡf, @string resourceVersion) => cache_package.Bookmark⁔(Ꮡf, resourceVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Replace(this ж<RealFIFO> Ꮡf, slice<any> newItems, @string resourceVersion) => cache_package.Replace⁔(Ꮡf, newItems, resourceVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Resync(this ж<RealFIFO> Ꮡf) => cache_package.Resync⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static TransformFunc Transformer(this ref RealFIFO f) => cache_package.Transformer⁔(ref f);
}
partial class cacheᴛReflector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this ref Reflector r) => cache_package.Name⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string TypeDescription(this ref Reflector r) => cache_package.TypeDescription⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Run(this ж<Reflector> Ꮡr, /*<-*/channel<EmptyStruct> stopCh) => cache_package.Run⁔(Ꮡr, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RunWithContext(this ж<Reflector> Ꮡr, context.Context ctx) => cache_package.RunWithContext⁔(Ꮡr, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (/*<-*/channel<time.Time>, Func<bool>) resyncChan(this ref Reflector r) => cache_package.resyncChan⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error ListAndWatch(this ж<Reflector> Ꮡr, /*<-*/channel<EmptyStruct> stopCh) => cache_package.ListAndWatch⁔(Ꮡr, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error ListAndWatchWithContext(this ж<Reflector> Ꮡr, context.Context ctx) => cache_package.ListAndWatchWithContext⁔(Ꮡr, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void startResync(this ж<Reflector> Ꮡr, context.Context ctx, channel<error> resyncerrc) => cache_package.startResync⁔(Ꮡr, ctx, resyncerrc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error watchWithResync(this ж<Reflector> Ꮡr, context.Context ctx, watch.Interface w) => cache_package.watchWithResync⁔(Ꮡr, ctx, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error watch(this ж<Reflector> Ꮡr, context.Context ctx, watch.Interface w, channel<error> resyncerrc) => cache_package.watch⁔(Ꮡr, ctx, w, resyncerrc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error list(this ж<Reflector> Ꮡr, context.Context ctx) => cache_package.list⁔(Ꮡr, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (watch.Interface, error) watchList(this ж<Reflector> Ꮡr, context.Context ctx) => cache_package.watchList⁔(Ꮡr, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error syncWith(this ref Reflector r, slice<global::go.k8s.io.apimachinery.pkg.runtime_package.Object> items, @string resourceVersion) => cache_package.syncWith⁔(ref r, items, resourceVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string LastSyncResourceVersion(this ж<Reflector> Ꮡr) => cache_package.LastSyncResourceVersion⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setLastSyncResourceVersion(this ж<Reflector> Ꮡr, @string v) => cache_package.setLastSyncResourceVersion⁔(Ꮡr, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string relistResourceVersion(this ж<Reflector> Ꮡr) => cache_package.relistResourceVersion⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string rewatchResourceVersion(this ж<Reflector> Ꮡr) => cache_package.rewatchResourceVersion⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setIsLastSyncResourceVersionUnavailable(this ж<Reflector> Ꮡr, bool isUnavailable) => cache_package.setIsLastSyncResourceVersionUnavailable⁔(Ꮡr, isUnavailable);
}
partial class cacheᴛResourceEventHandlerDetailedFuncs {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnAdd(this ResourceEventHandlerDetailedFuncs r, any obj, bool isInInitialList) => cache_package.OnAdd⁔(r, obj, isInInitialList);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnUpdate(this ResourceEventHandlerDetailedFuncs r, any oldObj, any newObj) => cache_package.OnUpdate⁔(r, oldObj, newObj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnDelete(this ResourceEventHandlerDetailedFuncs r, any obj) => cache_package.OnDelete⁔(r, obj);
}
partial class cacheᴛResourceEventHandlerFuncs {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnAdd(this ResourceEventHandlerFuncs r, any obj, bool isInInitialList) => cache_package.OnAdd⁔(r, obj, isInInitialList);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnUpdate(this ResourceEventHandlerFuncs r, any oldObj, any newObj) => cache_package.OnUpdate⁔(r, oldObj, newObj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnDelete(this ResourceEventHandlerFuncs r, any obj) => cache_package.OnDelete⁔(r, obj);
}
partial class cacheᴛSyncResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AsError(this SyncResult c) => cache_package.AsError⁔(c);
}
partial class cacheᴛTTLPolicy {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool IsExpired(this ref TTLPolicy p, ж<TimestampedEntry> Ꮡobj) => cache_package.IsExpired⁔(ref p, Ꮡobj);
}
partial class cacheᴛTransactionError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref TransactionError t) => cache_package.Error⁔(ref t);
}
partial class cacheᴛTypedFilteringResourceEventHandler {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnAdd<T, TΔObject>(this TypedFilteringResourceEventHandler<T, TΔObject> r, T obj, bool isInInitialList) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnAdd⁔<T, TΔObject>(r, obj, isInInitialList);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void OnUpdate<T, TΔObject>(this TypedFilteringResourceEventHandler<T, TΔObject> r, T oldObj, T newObj) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnUpdate⁔<T, TΔObject>(r, oldObj, newObj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnDelete<T, TΔObject>(this TypedFilteringResourceEventHandler<T, TΔObject> r, DeletedObject<T, TΔObject> obj) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnDelete⁔<T, TΔObject>(r, obj);
}
partial class cacheᴛTypedResourceEventHandlerDetailedFuncs {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnAdd<T, TΔObject>(this TypedResourceEventHandlerDetailedFuncs<T, TΔObject> r, T obj, bool isInInitialList) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnAdd⁔<T, TΔObject>(r, obj, isInInitialList);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnUpdate<T, TΔObject>(this TypedResourceEventHandlerDetailedFuncs<T, TΔObject> r, T oldObj, T newObj) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnUpdate⁔<T, TΔObject>(r, oldObj, newObj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnDelete<T, TΔObject>(this TypedResourceEventHandlerDetailedFuncs<T, TΔObject> r, DeletedObject<T, TΔObject> obj) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnDelete⁔<T, TΔObject>(r, obj);
}
partial class cacheᴛTypedResourceEventHandlerFuncs {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnAdd<T, TΔObject>(this TypedResourceEventHandlerFuncs<T, TΔObject> r, T obj, bool isInInitialList) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnAdd⁔<T, TΔObject>(r, obj, isInInitialList);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnUpdate<T, TΔObject>(this TypedResourceEventHandlerFuncs<T, TΔObject> r, T oldObj, T newObj) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnUpdate⁔<T, TΔObject>(r, oldObj, newObj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void OnDelete<T, TΔObject>(this TypedResourceEventHandlerFuncs<T, TΔObject> r, DeletedObject<T, TΔObject> obj) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnDelete⁔<T, TΔObject>(r, obj);
}
partial class cacheᴛUndeltaStore {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Bookmark(this UndeltaStore recvᴛ, @string rv) => cache_package.Bookmark⁔(recvᴛ, rv);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, bool, error) Get(this UndeltaStore recvᴛ, any obj) => cache_package.Get⁔(recvᴛ, obj);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, bool, error) GetByKey(this UndeltaStore recvᴛ, @string key) => cache_package.GetByKey⁔(recvᴛ, key);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string LastStoreSyncResourceVersion(this UndeltaStore recvᴛ) => cache_package.LastStoreSyncResourceVersion⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<any> List(this UndeltaStore recvᴛ) => cache_package.List⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ListKeys(this UndeltaStore recvᴛ) => cache_package.ListKeys⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Resync(this UndeltaStore recvᴛ) => cache_package.Resync⁔(recvᴛ);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Add(this ref UndeltaStore u, any obj) => cache_package.Add⁔(ref u, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Update(this ref UndeltaStore u, any obj) => cache_package.Update⁔(ref u, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Delete(this ref UndeltaStore u, any obj) => cache_package.Delete⁔(ref u, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Replace(this ref UndeltaStore u, slice<any> list, @string resourceVersion) => cache_package.Replace⁔(ref u, list, resourceVersion);
}
partial class cacheᴛVeryShortWatchError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref VeryShortWatchError e) => cache_package.Error⁔(ref e);
}
partial class cacheᴛcache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TransactionError> Transaction(this ref cache_package.cache c, params ꓸꓸꓸTransaction txnsʗp) => cache_package.Transaction⁔(ref c, txnsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Add(this ref cache_package.cache c, any obj) => cache_package.Add⁔(ref c, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Update(this ref cache_package.cache c, any obj) => cache_package.Update⁔(ref c, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Delete(this ref cache_package.cache c, any obj) => cache_package.Delete⁔(ref c, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<any> List(this ref cache_package.cache c) => cache_package.List⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<@string> ListKeys(this ref cache_package.cache c) => cache_package.ListKeys⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string LastStoreSyncResourceVersion(this ref cache_package.cache c) => cache_package.LastStoreSyncResourceVersion⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Bookmark(this ref cache_package.cache c, @string rv) => cache_package.Bookmark⁔(ref c, rv);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Indexers GetIndexers(this ref cache_package.cache c) => cache_package.GetIndexers⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<any>, error) Index(this ref cache_package.cache c, @string indexName, any obj) => cache_package.Index⁔(ref c, indexName, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<@string>, error) IndexKeys(this ref cache_package.cache c, @string indexName, @string indexedValue) => cache_package.IndexKeys⁔(ref c, indexName, indexedValue);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static slice<@string> ListIndexFuncValues(this ref cache_package.cache c, @string indexName) => cache_package.ListIndexFuncValues⁔(ref c, indexName);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<any>, error) ByIndex(this ref cache_package.cache c, @string indexName, @string indexedValue) => cache_package.ByIndex⁔(ref c, indexName, indexedValue);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error AddIndexers(this ref cache_package.cache c, Indexers newIndexers) => cache_package.AddIndexers⁔(ref c, newIndexers);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (any item, bool exists, error err) Get(this ref cache_package.cache c, any obj) => cache_package.Get⁔(ref c, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (any item, bool exists, error err) GetByKey(this ref cache_package.cache c, @string key) => cache_package.GetByKey⁔(ref c, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Replace(this ref cache_package.cache c, slice<any> list, @string resourceVersion) => cache_package.Replace⁔(ref c, list, resourceVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Resync(this ref cache_package.cache c) => cache_package.Resync⁔(ref c);
}
partial class cacheᴛcontroller {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Run(this ж<controller> Ꮡc, /*<-*/channel<EmptyStruct> stopCh) => cache_package.Run⁔(Ꮡc, stopCh);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void RunWithContext(this ж<controller> Ꮡc, context.Context ctx) => cache_package.RunWithContext⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool HasSynced(this ref controller c) => cache_package.HasSynced⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static DoneChecker HasSyncedChecker(this ref controller c) => cache_package.HasSyncedChecker⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string LastSyncResourceVersion(this ж<controller> Ꮡc) => cache_package.LastSyncResourceVersion⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void processLoop(this ref controller c, context.Context ctx) => cache_package.processLoop⁔(ref c, ctx);
}
partial class cacheᴛdefaultCacheMutationDetector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Run(this ж<defaultCacheMutationDetector> Ꮡd, /*<-*/channel<EmptyStruct> stopCh) => cache_package.Run⁔(Ꮡd, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AddObject(this ж<defaultCacheMutationDetector> Ꮡd, any obj) => cache_package.AddObject⁔(Ꮡd, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CompareObjects(this ж<defaultCacheMutationDetector> Ꮡd) => cache_package.CompareObjects⁔(Ꮡd);
}
partial class cacheᴛdummyController {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RunWithContext(this ref dummyController v, context.Context _) => cache_package.RunWithContext⁔(ref v, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Run(this ref dummyController v, /*<-*/channel<EmptyStruct> stopCh) => cache_package.Run⁔(ref v, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool HasSynced(this ref dummyController v) => cache_package.HasSynced⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DoneChecker HasSyncedChecker(this ref dummyController v) => cache_package.HasSyncedChecker⁔(ref v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string LastSyncResourceVersion(this ref dummyController v) => cache_package.LastSyncResourceVersion⁔(ref v);
}
partial class cacheᴛdummyMutationDetector {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Run(this dummyMutationDetector _, /*<-*/channel<EmptyStruct> stopCh) => cache_package.Run⁔(_, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AddObject(this dummyMutationDetector _, any obj) => cache_package.AddObject⁔(_, obj);
}
partial class cacheᴛetcdObjectVersioner {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (uint64, error) ObjectResourceVersion(this etcdObjectVersioner a, global::go.k8s.io.apimachinery.pkg.runtime_package.Object obj) => cache_package.ObjectResourceVersion⁔(a, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint CompareResourceVersion(this etcdObjectVersioner a, global::go.k8s.io.apimachinery.pkg.runtime_package.Object lhs, global::go.k8s.io.apimachinery.pkg.runtime_package.Object rhs) => cache_package.CompareResourceVersion⁔(a, lhs, rhs);
}
partial class cacheᴛfakeThreadSafeMap {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Add(this fakeThreadSafeMap recvᴛ, @string key, any obj) => cache_package.Add⁔(recvᴛ, key, obj);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error AddIndexers(this fakeThreadSafeMap recvᴛ, Indexers newIndexers) => cache_package.AddIndexers⁔(recvᴛ, newIndexers);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Bookmark(this fakeThreadSafeMap recvᴛ, @string rv) => cache_package.Bookmark⁔(recvᴛ, rv);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<any>, error) ByIndex(this fakeThreadSafeMap recvᴛ, @string indexName, @string indexedValue) => cache_package.ByIndex⁔(recvᴛ, indexName, indexedValue);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void DeleteWithObject(this fakeThreadSafeMap recvᴛ, @string key, any obj) => cache_package.DeleteWithObject⁔(recvᴛ, key, obj);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, bool) Get(this fakeThreadSafeMap recvᴛ, @string key) => cache_package.Get⁔(recvᴛ, key);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Indexers GetIndexers(this fakeThreadSafeMap recvᴛ) => cache_package.GetIndexers⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<any>, error) Index(this fakeThreadSafeMap recvᴛ, @string indexName, any obj) => cache_package.Index⁔(recvᴛ, indexName, obj);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<@string>, error) IndexKeys(this fakeThreadSafeMap recvᴛ, @string indexName, @string indexedValue) => cache_package.IndexKeys⁔(recvᴛ, indexName, indexedValue);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string LastStoreSyncResourceVersion(this fakeThreadSafeMap recvᴛ) => cache_package.LastStoreSyncResourceVersion⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<any> List(this fakeThreadSafeMap recvᴛ) => cache_package.List⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> ListIndexFuncValues(this fakeThreadSafeMap recvᴛ, @string name) => cache_package.ListIndexFuncValues⁔(recvᴛ, name);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> ListKeys(this fakeThreadSafeMap recvᴛ) => cache_package.ListKeys⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Replace(this fakeThreadSafeMap recvᴛ, map<@string, any> arg1ᴛ, @string arg2ᴛ) => cache_package.Replace⁔(recvᴛ, arg1ᴛ, arg2ᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Resync(this fakeThreadSafeMap recvᴛ) => cache_package.Resync⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Update(this fakeThreadSafeMap recvᴛ, @string key, any obj) => cache_package.Update⁔(recvᴛ, key, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Delete(this ref fakeThreadSafeMap c, @string key) => cache_package.Delete⁔(ref c, key);
}
partial class cacheᴛgenericLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<global::go.k8s.io.apimachinery.pkg.runtime_package.Object> ret, error err) List(this ref genericLister s, labels.Selector selector) => cache_package.List⁔(ref s, selector);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static GenericNamespaceLister ByNamespace(this ref genericLister s, @string @namespace) => cache_package.ByNamespace⁔(ref s, @namespace);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (global::go.k8s.io.apimachinery.pkg.runtime_package.Object, error) Get(this ref genericLister s, @string name) => cache_package.Get⁔(ref s, name);
}
partial class cacheᴛgenericNamespaceLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<global::go.k8s.io.apimachinery.pkg.runtime_package.Object> ret, error err) List(this ref genericNamespaceLister s, labels.Selector selector) => cache_package.List⁔(ref s, selector);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (global::go.k8s.io.apimachinery.pkg.runtime_package.Object, error) Get(this ref genericNamespaceLister s, @string name) => cache_package.Get⁔(ref s, name);
}
partial class cacheᴛheapData {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Less(this ref heapData h, nint i, nint j) => cache_package.Less⁔(ref h, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this ref heapData h) => cache_package.Len⁔(ref h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this ref heapData h, nint i, nint j) => cache_package.Swap⁔(ref h, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Push(this ref heapData h, any kv) => cache_package.Push⁔(ref h, kv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Pop(this ref heapData h) => cache_package.Pop⁔(ref h);
}
partial class cacheᴛinitialEventsEndBookmarkTicker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void observeLastEventTimeStamp(this ref initialEventsEndBookmarkTicker t, time.Time lastEventObserveTime) => cache_package.observeLastEventTimeStamp⁔(ref t, lastEventObserveTime);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void warnIfExpired(this ref initialEventsEndBookmarkTicker t) => cache_package.warnIfExpired⁔(ref t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error produceWarningIfExpired(this ref initialEventsEndBookmarkTicker t) => cache_package.produceWarningIfExpired⁔(ref t);
}
partial class cacheᴛlistWatcherWithWatchListSemanticsWrapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsWatchListSemanticsUnSupported(this ref listWatcherWithWatchListSemanticsWrapper lw) => cache_package.IsWatchListSemanticsUnSupported⁔(ref lw);
}
partial class cacheᴛlisterWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (global::go.k8s.io.apimachinery.pkg.runtime_package.Object, error) ListWithContext(this listerWrapper l, context.Context ctx, metav1.ListOptions options) => cache_package.ListWithContext⁔(l, ctx, options);
}
partial class cacheᴛmutationCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, bool, error) GetByKey(this ж<mutationCache> Ꮡc, @string key) => cache_package.GetByKey⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<any>, error) ByIndex(this ж<mutationCache> Ꮡc, @string name, @string indexKey) => cache_package.ByIndex⁔(Ꮡc, name, indexKey);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static global::go.k8s.io.apimachinery.pkg.runtime_package.Object newerObject(this ref mutationCache c, @string key, global::go.k8s.io.apimachinery.pkg.runtime_package.Object backing) => cache_package.newerObject⁔(ref c, key, backing);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Mutation(this ж<mutationCache> Ꮡc, any obj) => cache_package.Mutation⁔(Ꮡc, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void OnAddOrUpdate(this ж<mutationCache> Ꮡc, global::go.k8s.io.apimachinery.pkg.runtime_package.Object obj) => cache_package.OnAddOrUpdate⁔(Ꮡc, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void OnDelete(this ж<mutationCache> Ꮡc, global::go.k8s.io.apimachinery.pkg.runtime_package.Object obj) => cache_package.OnDelete⁔(Ꮡc, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void @internal(this ref mutationCache c) => cache_package.internal⁔(ref c);
}
partial class cacheᴛnoopInformerMetricsProvider {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static GaugeMetric NewQueuedItemMetric(this noopInformerMetricsProvider _Δp0, InformerNameAndResource _Δp1) => cache_package.NewQueuedItemMetric⁔(_Δp0, _Δp1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static HistogramMetric NewProcessingLatencyMetric(this noopInformerMetricsProvider _Δp0, InformerNameAndResource _Δp1) => cache_package.NewProcessingLatencyMetric⁔(_Δp0, _Δp1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static GaugeMetric NewStoreResourceVersionMetric(this noopInformerMetricsProvider _Δp0, InformerNameAndResource _Δp1) => cache_package.NewStoreResourceVersionMetric⁔(_Δp0, _Δp1);
}
partial class cacheᴛnoopMetric {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Inc(this noopMetric _) => cache_package.Inc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Dec(this noopMetric _) => cache_package.Dec⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Observe(this noopMetric _Δp0, float64 _Δp1) => cache_package.Observe⁔(_Δp0, _Δp1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this noopMetric _Δp0, float64 _Δp1) => cache_package.Set⁔(_Δp0, _Δp1);
}
partial class cacheᴛnoopMetricsProvider {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static CounterMetric NewListsMetric(this noopMetricsProvider _, @string name) => cache_package.NewListsMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SummaryMetric NewListDurationMetric(this noopMetricsProvider _, @string name) => cache_package.NewListDurationMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SummaryMetric NewItemsInListMetric(this noopMetricsProvider _, @string name) => cache_package.NewItemsInListMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static CounterMetric NewWatchesMetric(this noopMetricsProvider _, @string name) => cache_package.NewWatchesMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static CounterMetric NewShortWatchesMetric(this noopMetricsProvider _, @string name) => cache_package.NewShortWatchesMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SummaryMetric NewWatchDurationMetric(this noopMetricsProvider _, @string name) => cache_package.NewWatchDurationMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SummaryMetric NewItemsInWatchMetric(this noopMetricsProvider _, @string name) => cache_package.NewItemsInWatchMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static GaugeMetric NewLastResourceVersionMetric(this noopMetricsProvider _, @string name) => cache_package.NewLastResourceVersionMetric⁔(_, name);
}
partial class cacheᴛnoopTicker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<time.Time> C(this ref noopTicker t) => cache_package.C⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Stop(this ref noopTicker t) => cache_package.Stop⁔(ref t);
}
partial class cacheᴛprocessorListener {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool HasSynced(this ref processorListener p) => cache_package.HasSynced⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DoneChecker HasSyncedChecker(this ref processorListener p) => cache_package.HasSyncedChecker⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<EmptyStruct> ShutdownChan(this ref processorListener p) => cache_package.ShutdownChan⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void add(this ref processorListener p, any notification) => cache_package.add⁔(ref p, notification);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void pop(this ж<processorListener> Ꮡp) => cache_package.pop⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void run(this ж<processorListener> Ꮡp) => cache_package.run⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void watchSynced(this ref processorListener p) => cache_package.watchSynced⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldResync(this ж<processorListener> Ꮡp, time.Time now) => cache_package.shouldResync⁔(Ꮡp, now);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void determineNextResync(this ж<processorListener> Ꮡp, time.Time now) => cache_package.determineNextResync⁔(Ꮡp, now);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setResyncPeriod(this ж<processorListener> Ꮡp, time.Duration resyncPeriod) => cache_package.setResyncPeriod⁔(Ꮡp, resyncPeriod);
}
partial class cacheᴛretryWithDeadlineImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref retryWithDeadlineImpl r) => cache_package.reset⁔(ref r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void After(this ref retryWithDeadlineImpl r, error err) => cache_package.After⁔(ref r, err);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool ShouldRetry(this ref retryWithDeadlineImpl r) => cache_package.ShouldRetry⁔(ref r);
}
partial class cacheᴛsharedIndexInformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetWatchErrorHandler(this ж<sharedIndexInformer> Ꮡs, WatchErrorHandler handler) => cache_package.SetWatchErrorHandler⁔(Ꮡs, handler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetWatchErrorHandlerWithContext(this ж<sharedIndexInformer> Ꮡs, WatchErrorHandlerWithContext handler) => cache_package.SetWatchErrorHandlerWithContext⁔(Ꮡs, handler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetTransform(this ж<sharedIndexInformer> Ꮡs, TransformFunc handler) => cache_package.SetTransform⁔(Ꮡs, handler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Run(this ж<sharedIndexInformer> Ꮡs, /*<-*/channel<EmptyStruct> stopCh) => cache_package.Run⁔(Ꮡs, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RunWithContext(this ж<sharedIndexInformer> Ꮡs, context.Context ctx) => cache_package.RunWithContext⁔(Ꮡs, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool HasStarted(this ж<sharedIndexInformer> Ꮡs) => cache_package.HasStarted⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool HasSynced(this ref sharedIndexInformer s) => cache_package.HasSynced⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DoneChecker HasSyncedChecker(this ж<sharedIndexInformer> Ꮡs) => cache_package.HasSyncedChecker⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string LastSyncResourceVersion(this ж<sharedIndexInformer> Ꮡs) => cache_package.LastSyncResourceVersion⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Store GetStore(this ref sharedIndexInformer s) => cache_package.GetStore⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Indexer GetIndexer(this ref sharedIndexInformer s) => cache_package.GetIndexer⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error AddIndexers(this ж<sharedIndexInformer> Ꮡs, Indexers indexers) => cache_package.AddIndexers⁔(Ꮡs, indexers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Controller GetController(this ж<sharedIndexInformer> Ꮡs) => cache_package.GetController⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ResourceEventHandlerRegistration, error) AddEventHandler(this ж<sharedIndexInformer> Ꮡs, ResourceEventHandler handler) => cache_package.AddEventHandler⁔(Ꮡs, handler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ResourceEventHandlerRegistration, error) AddEventHandlerWithResyncPeriod(this ж<sharedIndexInformer> Ꮡs, ResourceEventHandler handler, time.Duration resyncPeriodʗp) => cache_package.AddEventHandlerWithResyncPeriod⁔(Ꮡs, handler, resyncPeriodʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ResourceEventHandlerRegistration, error) AddEventHandlerWithOptions(this ж<sharedIndexInformer> Ꮡs, ResourceEventHandler handler, HandlerOptions options) => cache_package.AddEventHandlerWithOptions⁔(Ꮡs, handler, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handleDeltas(this ж<sharedIndexInformer> Ꮡs, logr.Logger logger, any obj, bool isInInitialList) => cache_package.handleDeltas⁔(Ꮡs, logger, obj, isInInitialList);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handleBatchDeltas(this ж<sharedIndexInformer> Ꮡs, logr.Logger logger, slice<Delta> deltas, bool isInInitialList) => cache_package.handleBatchDeltas⁔(Ꮡs, logger, deltas, isInInitialList);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void OnAdd(this ref sharedIndexInformer s, any obj, bool isInInitialList) => cache_package.OnAdd⁔(ref s, obj, isInInitialList);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void OnUpdate(this ref sharedIndexInformer s, any old, any @new) => cache_package.OnUpdate⁔(ref s, old, @new);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void OnDelete(this ref sharedIndexInformer s, any old) => cache_package.OnDelete⁔(ref s, old);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsStopped(this ж<sharedIndexInformer> Ꮡs) => cache_package.IsStopped⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error RemoveEventHandler(this ж<sharedIndexInformer> Ꮡs, ResourceEventHandlerRegistration handle) => cache_package.RemoveEventHandler⁔(Ꮡs, handle);
}
partial class cacheᴛsharedIndexInformerDone {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Name(this ref sharedIndexInformerDone sd) => cache_package.Name⁔(ref sd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<EmptyStruct> Done(this ref sharedIndexInformerDone sd) => cache_package.Done⁔(ref sd);
}
partial class cacheᴛsharedProcessor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<processorListener> getListener(this ж<sharedProcessor> Ꮡp, ResourceEventHandlerRegistration registration) => cache_package.getListener⁔(Ꮡp, registration);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ResourceEventHandlerRegistration, bool) addListener(this ж<sharedProcessor> Ꮡp, ж<processorListener> Ꮡlistener) => cache_package.addListener⁔(Ꮡp, Ꮡlistener);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error removeListener(this ж<sharedProcessor> Ꮡp, ResourceEventHandlerRegistration handle) => cache_package.removeListener⁔(Ꮡp, handle);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void distribute(this ж<sharedProcessor> Ꮡp, any obj, bool sync) => cache_package.distribute⁔(Ꮡp, obj, sync);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void run(this ж<sharedProcessor> Ꮡp, context.Context ctx) => cache_package.run⁔(Ꮡp, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool shouldResync(this ж<sharedProcessor> Ꮡp) => cache_package.shouldResync⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void resyncCheckPeriodChanged(this ж<sharedProcessor> Ꮡp, logr.Logger logger, time.Duration resyncCheckPeriod) => cache_package.resyncCheckPeriodChanged⁔(Ꮡp, logger, resyncCheckPeriod);
}
partial class cacheᴛstoreIndex {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref storeIndex i) => cache_package.reset⁔(ref i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (sets.Set<@string>, error) getKeysFromIndex(this ref storeIndex i, @string indexName, any obj) => cache_package.getKeysFromIndex⁔(ref i, indexName, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (sets.Set<@string>, error) getKeysByIndex(this ref storeIndex i, @string indexName, @string indexedValue) => cache_package.getKeysByIndex⁔(ref i, indexName, indexedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> getIndexValues(this ref storeIndex i, @string indexName) => cache_package.getIndexValues⁔(ref i, indexName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error addIndexers(this ref storeIndex i, Indexers newIndexers) => cache_package.addIndexers⁔(ref i, newIndexers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void updateSingleIndex(this ref storeIndex i, @string name, any oldObj, any newObj, @string key) => cache_package.updateSingleIndex⁔(ref i, name, oldObj, newObj, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void updateIndices(this ref storeIndex i, any oldObj, any newObj, @string key) => cache_package.updateIndices⁔(ref i, oldObj, newObj, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addKeyToIndex(this ref storeIndex i, @string key, @string indexValue, index index) => cache_package.addKeyToIndex⁔(ref i, key, indexValue, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void deleteKeyFromIndex(this ref storeIndex i, @string key, @string indexValue, index index) => cache_package.deleteKeyFromIndex⁔(ref i, key, indexValue, index);
}
partial class cacheᴛthreadSafeMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Transaction(this ж<threadSafeMap> Ꮡc, params ꓸꓸꓸThreadSafeStoreTransaction txnsʗp) => cache_package.Transaction⁔(Ꮡc, txnsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add(this ж<threadSafeMap> Ꮡc, @string key, any obj) => cache_package.Add⁔(Ꮡc, key, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addLocked(this ref threadSafeMap c, @string key, any obj) => cache_package.addLocked⁔(ref c, key, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Update(this ж<threadSafeMap> Ꮡc, @string key, any obj) => cache_package.Update⁔(Ꮡc, key, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void updateLocked(this ref threadSafeMap c, @string key, any obj) => cache_package.updateLocked⁔(ref c, key, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this ж<threadSafeMap> Ꮡc, @string key) => cache_package.Delete⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeleteWithObject(this ж<threadSafeMap> Ꮡc, @string key, any obj) => cache_package.DeleteWithObject⁔(Ꮡc, key, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void deleteLocked(this ref threadSafeMap c, @string key) => cache_package.deleteLocked⁔(ref c, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any item, bool exists) Get(this ж<threadSafeMap> Ꮡc, @string key) => cache_package.Get⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<any> List(this ж<threadSafeMap> Ꮡc) => cache_package.List⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ListKeys(this ж<threadSafeMap> Ꮡc) => cache_package.ListKeys⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Replace(this ж<threadSafeMap> Ꮡc, map<@string, any> items, @string resourceVersion) => cache_package.Replace⁔(Ꮡc, items, resourceVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<any>, error) Index(this ж<threadSafeMap> Ꮡc, @string indexName, any obj) => cache_package.Index⁔(Ꮡc, indexName, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string LastStoreSyncResourceVersion(this ж<threadSafeMap> Ꮡc) => cache_package.LastStoreSyncResourceVersion⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Bookmark(this ж<threadSafeMap> Ꮡc, @string rv) => cache_package.Bookmark⁔(Ꮡc, rv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<any>, error) ByIndex(this ж<threadSafeMap> Ꮡc, @string indexName, @string indexedValue) => cache_package.ByIndex⁔(Ꮡc, indexName, indexedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<@string>, error) IndexKeys(this ж<threadSafeMap> Ꮡc, @string indexName, @string indexedValue) => cache_package.IndexKeys⁔(Ꮡc, indexName, indexedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> ListIndexFuncValues(this ж<threadSafeMap> Ꮡc, @string indexName) => cache_package.ListIndexFuncValues⁔(Ꮡc, indexName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Indexers GetIndexers(this ref threadSafeMap c) => cache_package.GetIndexers⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AddIndexers(this ж<threadSafeMap> Ꮡc, Indexers newIndexers) => cache_package.AddIndexers⁔(Ꮡc, newIndexers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Resync(this ref threadSafeMap c) => cache_package.Resync⁔(ref c);
}
partial class cacheᴛtombstone {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static global::go.k8s.io.apimachinery.pkg.runtime_package.Object DeepCopyObject(this ref tombstone t) => cache_package.DeepCopyObject⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static schema.ObjectKind GetObjectKind(this ref tombstone t) => cache_package.GetObjectKind⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetNamespace(this ref tombstone t) => cache_package.GetNamespace⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetNamespace(this ref tombstone t, @string @namespace) => cache_package.SetNamespace⁔(ref t, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetName(this ref tombstone t) => cache_package.GetName⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetName(this ref tombstone t, @string name) => cache_package.SetName⁔(ref t, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetGenerateName(this ref tombstone t) => cache_package.GetGenerateName⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetGenerateName(this ref tombstone t, @string name) => cache_package.SetGenerateName⁔(ref t, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static types.UID GetUID(this ref tombstone t) => cache_package.GetUID⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetUID(this ref tombstone t, types.UID uid) => cache_package.SetUID⁔(ref t, uid);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetResourceVersion(this ref tombstone t) => cache_package.GetResourceVersion⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetResourceVersion(this ref tombstone t, @string version) => cache_package.SetResourceVersion⁔(ref t, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int64 GetGeneration(this ref tombstone t) => cache_package.GetGeneration⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetGeneration(this ref tombstone t, int64 generation) => cache_package.SetGeneration⁔(ref t, generation);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GetSelfLink(this ref tombstone t) => cache_package.GetSelfLink⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetSelfLink(this ref tombstone t, @string selfLink) => cache_package.SetSelfLink⁔(ref t, selfLink);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static metav1.Time GetCreationTimestamp(this ref tombstone t) => cache_package.GetCreationTimestamp⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetCreationTimestamp(this ref tombstone t, metav1.Time timestamp) => cache_package.SetCreationTimestamp⁔(ref t, timestamp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<metav1.Time> GetDeletionTimestamp(this ref tombstone t) => cache_package.GetDeletionTimestamp⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetDeletionTimestamp(this ref tombstone t, ж<metav1.Time> Ꮡtimestamp) => cache_package.SetDeletionTimestamp⁔(ref t, Ꮡtimestamp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<int64> GetDeletionGracePeriodSeconds(this ref tombstone t) => cache_package.GetDeletionGracePeriodSeconds⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetDeletionGracePeriodSeconds(this ref tombstone t, ж<int64> _) => cache_package.SetDeletionGracePeriodSeconds⁔(ref t, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static map<@string, @string> GetLabels(this ref tombstone t) => cache_package.GetLabels⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetLabels(this ref tombstone t, map<@string, @string> labels) => cache_package.SetLabels⁔(ref t, labels);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static map<@string, @string> GetAnnotations(this ref tombstone t) => cache_package.GetAnnotations⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetAnnotations(this ref tombstone t, map<@string, @string> annotations) => cache_package.SetAnnotations⁔(ref t, annotations);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> GetFinalizers(this ref tombstone t) => cache_package.GetFinalizers⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetFinalizers(this ref tombstone t, slice<@string> finalizers) => cache_package.SetFinalizers⁔(ref t, finalizers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<metav1.OwnerReference> GetOwnerReferences(this ref tombstone t) => cache_package.GetOwnerReferences⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetOwnerReferences(this ref tombstone t, slice<metav1.OwnerReference> _) => cache_package.SetOwnerReferences⁔(ref t, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<metav1.ManagedFieldsEntry> GetManagedFields(this ref tombstone t) => cache_package.GetManagedFields⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetManagedFields(this ref tombstone t, slice<metav1.ManagedFieldsEntry> managedFields) => cache_package.SetManagedFields⁔(ref t, managedFields);
}
partial class cacheᴛtypedIndexer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<T>, error) TypedIndex<T>(this typedIndexer<T> i, @string indexName, T obj) => cache_package.TypedIndex⁔<T>(i, indexName, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<T>, error) ByTypedIndex<T>(this typedIndexer<T> i, @string indexName, @string indexedValue) => cache_package.ByTypedIndex⁔<T>(i, indexName, indexedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error AddTypedIndexers<T>(this typedIndexer<T> i, TypedIndexers<T> newIndexers) => cache_package.AddTypedIndexers⁔<T>(i, newIndexers);
}
partial class cacheᴛtypedResourceEventHandler {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void OnAdd<T, TΔObject>(this ref typedResourceEventHandler<T, TΔObject> h, any obj, bool isInitialList) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnAdd⁔<T, TΔObject>(ref h, obj, isInitialList);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void OnUpdate<T, TΔObject>(this ref typedResourceEventHandler<T, TΔObject> h, any oldObj, any newObj) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnUpdate⁔<T, TΔObject>(ref h, oldObj, newObj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void OnDelete<T, TΔObject>(this ref typedResourceEventHandler<T, TΔObject> h, any obj) where TΔObject : struct, ObjectΔshape<T> => cache_package.OnDelete⁔<T, TΔObject>(ref h, obj);
}
partial class cacheᴛtypedSharedIndexInformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ResourceEventHandlerRegistration, error) AddTypedEventHandler<T, TΔObject>(this typedSharedIndexInformer<T, TΔObject> s, TypedResourceEventHandler<T, TΔObject> handler, params ꓸꓸꓸHandlerOptions optionsʗp) where TΔObject : struct, ObjectΔshape<T> => cache_package.AddTypedEventHandler⁔<T, TΔObject>(s, handler, optionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error AddTypedIndexers<T, TΔObject>(this typedSharedIndexInformer<T, TΔObject> s, TypedIndexers<T> indexers) where TΔObject : struct, ObjectΔshape<T> => cache_package.AddTypedIndexers⁔<T, TΔObject>(s, indexers);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedIndexer<T> GetTypedIndexer<T, TΔObject>(this typedSharedIndexInformer<T, TΔObject> s) where TΔObject : struct, ObjectΔshape<T> => cache_package.GetTypedIndexer⁔<T, TΔObject>(s);
}
partial class cacheᴛwatcherWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (watch.Interface, error) WatchWithContext(this watcherWrapper l, context.Context ctx, metav1.ListOptions options) => cache_package.WatchWithContext⁔(l, ctx, options);
}
// </MethodForwarders>
