using Qdrant.Client.Grpc;

namespace DndMcpAICsharpFun.Infrastructure.Qdrant;

/// <summary>
/// Pure builders that map <see cref="QdrantQuantizationOptions"/> onto Qdrant gRPC types:
/// the scalar int8 <see cref="QuantizationConfig"/> for collection setup, and the
/// rescoring <see cref="SearchParams"/> for queries. Kept side-effect-free so the mapping is
/// unit-tested independently of the (coverage-excluded) client wiring.
/// </summary>
public static class QdrantQuantization
{
    /// <summary>The scalar int8 quantization config, or <c>null</c> when quantization is disabled.</summary>
    public static QuantizationConfig? ConfigFor(QdrantQuantizationOptions o) =>
        o.Enabled
            ? new QuantizationConfig
            {
                Scalar = ScalarInt8(o),
            }
            : null;

    /// <summary>The update-collection diff that adds scalar int8 quantization in place.</summary>
    public static QuantizationConfigDiff? DiffFor(QdrantQuantizationOptions o) =>
        o.Enabled
            ? new QuantizationConfigDiff
            {
                Scalar = ScalarInt8(o),
            }
            : null;

    /// <summary>Search params that rescore an oversampled candidate set against the original
    /// vectors, or <c>null</c> when quantization/rescoring is off (plain search).</summary>
    public static SearchParams? SearchParamsFor(QdrantQuantizationOptions o) =>
        o.Enabled && o.Rescore
            ? new SearchParams
            {
                Quantization = new QuantizationSearchParams
                {
                    Rescore = true,
                    Oversampling = o.Oversampling,
                },
            }
            : null;

    // AlwaysRam=true maps to Memory.Pinned ("loaded in RAM and never evicted"); false leaves
    // Memory unset so the server keeps following the main-storage config, exactly as the
    // deprecated always_ram=false did.
    private static ScalarQuantization ScalarInt8(QdrantQuantizationOptions o)
    {
        var scalar = new ScalarQuantization { Type = QuantizationType.Int8, Quantile = o.Quantile };
        if (o.AlwaysRam)
        {
            scalar.Memory = Memory.Pinned;
        }
        return scalar;
    }
}
