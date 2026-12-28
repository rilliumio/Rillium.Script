namespace Rillium.Script
{
    internal static class FunctionHelpers
    {
        public static List<FunctionInfo> DefaultFunctions()
        {
            return new List<FunctionInfo>()
            {
                Number(nameof(Math.Abs), Math.Abs),
                Number(nameof(Math.Acos), Math.Acos),
                Number(nameof(Math.Acosh), Math.Acosh),
                Number(nameof(Math.Asin), Math.Asin),
                Number(nameof(Math.Asinh), Math.Asinh),
                Number(nameof(Math.Atan), Math.Atan),
                Number(nameof(Math.Atan2), Math.Atan2),
                Number(nameof(Math.Atanh), Math.Atanh),
                Number(nameof(Math.BitDecrement), Math.BitDecrement),
                Number(nameof(Math.BitIncrement), Math.BitIncrement),
                Number(nameof(Math.Cbrt), Math.Cbrt),
                Number(nameof(Math.Ceiling), Math.Ceiling),
                Number(nameof(Math.Clamp), Math.Clamp),
                Number(nameof(Math.CopySign), Math.CopySign),
                Number(nameof(Math.Cos), Math.Cos),
                Number(nameof(Math.Cosh), Math.Cosh),
                Number(nameof(Math.E), () => Math.E),
                Number(nameof(Math.Exp), Math.Exp),
                Number(nameof(Math.Floor), Math.Floor),
                Number(nameof(Math.FusedMultiplyAdd), Math.FusedMultiplyAdd),
                Number(nameof(Math.IEEERemainder), Math.IEEERemainder),
                Number(nameof(Math.ILogB), a => Math.ILogB(a)),
                Number(nameof(Math.Log), a => Math.Log(a)),
                Number(nameof(Math.Log10), Math.Log10),
                Number(nameof(Math.Log2), Math.Log2),
                Number(nameof(Math.Max), Math.Max),
                Number(nameof(Math.MaxMagnitude), Math.MaxMagnitude),
                Number(nameof(Math.Min), Math.Min),
                Number(nameof(Math.MinMagnitude), Math.MinMagnitude),
                Number(nameof(Math.PI), () => Math.PI),
                Number(nameof(Math.Pow), Math.Pow),
                Number(nameof(Math.ReciprocalEstimate), Math.ReciprocalEstimate),
                Number(nameof(Math.ReciprocalSqrtEstimate), Math.ReciprocalSqrtEstimate),
                Number(nameof(Math.Round), Math.Round),
                Number(nameof(Math.Round), (a, b) => Math.Round(a, (int)b)),
                Number(nameof(Math.ScaleB), (a, b) => Math.ScaleB(a, (int)b)),
                Number(nameof(Math.Sign), a => Math.Sign(a)),
                Number(nameof(Math.Sin), Math.Sin),
                Number(nameof(Math.Sinh), Math.Sinh),
                Number(nameof(Math.Sqrt), Math.Sqrt),
                Number(nameof(Math.Tan), Math.Tan),
                Number(nameof(Math.Tanh), Math.Tanh),
                Number(nameof(Math.Tau), () => Math.Tau),
                Number(nameof(Math.Truncate), Math.Truncate),
            };
        }

        private static FunctionInfo Number(string name, Func<double> function) =>
            FunctionInfo.Sync(name, LiteralTypeId.Number, _ => function());

        private static FunctionInfo Number(string name, Func<double, double> function) =>
            FunctionInfo.Sync(name, LiteralTypeId.Number, a => function((double)a[0]), LiteralTypeId.Number);

        private static FunctionInfo Number(string name, Func<double, double, double> function) =>
            FunctionInfo.Sync(name, LiteralTypeId.Number, a => function((double)a[0], (double)a[1]),
                LiteralTypeId.Number, LiteralTypeId.Number);

        private static FunctionInfo Number(string name, Func<double, double, double, double> function) =>
            FunctionInfo.Sync(name, LiteralTypeId.Number, a => function((double)a[0], (double)a[1], (double)a[2]),
                LiteralTypeId.Number, LiteralTypeId.Number, LiteralTypeId.Number);
    }
}
