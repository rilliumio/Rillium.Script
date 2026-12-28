namespace Rillium.Script
{
    public class ScriptOptions
    {
        internal List<FunctionInfo> CustomFunctions { get; } = new List<FunctionInfo>();

        internal ScriptLimits Limits { get; private set; } = ScriptLimits.Default;

        /// <summary>
        ///     How deep brackets, blocks, conditionals and arrays can be nested. The default is 200.
        /// </summary>
        public int MaxNestingDepth
        {
            get => this.Limits.MaxNestingDepth;
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
                this.Limits = this.Limits with { MaxNestingDepth = value };
            }
        }

        /// <summary>
        ///     How many elements an array can have, including those of nested arrays.
        ///     The default is 1,000,000.
        /// </summary>
        public int MaxArrayElements
        {
            get => this.Limits.MaxArrayElements;
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
                this.Limits = this.Limits with { MaxArrayElements = value };
            }
        }

        // AddFunction (sync, returns value)

        public ScriptOptions AddFunction<TOut>(string name, Func<TOut> function) =>
            this.Add(FunctionInfo.Sync(
                name, TypeOf<TOut>(),
                _ => function()));

        public ScriptOptions AddFunction<T1, TOut>(string name, Func<T1, TOut> function) =>
            this.Add(FunctionInfo.Sync(
                name, TypeOf<TOut>(),
                args => function(Argument<T1>(args[0])),
                TypeOf<T1>()));

        public ScriptOptions AddFunction<T1, T2, TOut>(string name, Func<T1, T2, TOut> function) =>
            this.Add(FunctionInfo.Sync(
                name, TypeOf<TOut>(),
                args => function(Argument<T1>(args[0]), Argument<T2>(args[1])),
                TypeOf<T1>(), TypeOf<T2>()));

        // AddFunctionAsync (async, returns Task<TOut>)

        public ScriptOptions AddFunctionAsync<TOut>(string name, Func<Task<TOut>> function) =>
            this.Add(FunctionInfo.Async(
                name, TypeOf<TOut>(),
                async _ => await function()));

        public ScriptOptions AddFunctionAsync<T1, TOut>(string name, Func<T1, Task<TOut>> function) =>
            this.Add(FunctionInfo.Async(
                name, TypeOf<TOut>(),
                async args => await function(Argument<T1>(args[0])),
                TypeOf<T1>()));

        public ScriptOptions AddFunctionAsync<T1, T2, TOut>(string name, Func<T1, T2, Task<TOut>> function) =>
            this.Add(FunctionInfo.Async(
                name, TypeOf<TOut>(),
                async args => await function(Argument<T1>(args[0]), Argument<T2>(args[1])),
                TypeOf<T1>(), TypeOf<T2>()));

        // AddAction (sync, void)

        public ScriptOptions AddAction(string name, Action action) =>
            this.Add(FunctionInfo.Sync(
                name, LiteralTypeId.Null,
                _ => { action(); return null; }));

        public ScriptOptions AddAction<T1>(string name, Action<T1> action) =>
            this.Add(FunctionInfo.Sync(
                name, LiteralTypeId.Null,
                args => { action(Argument<T1>(args[0])); return null; },
                TypeOf<T1>()));

        public ScriptOptions AddAction<T1, T2>(string name, Action<T1, T2> action) =>
            this.Add(FunctionInfo.Sync(
                name, LiteralTypeId.Null,
                args => { action(Argument<T1>(args[0]), Argument<T2>(args[1])); return null; },
                TypeOf<T1>(), TypeOf<T2>()));

        // AddActionAsync (async, void)

        public ScriptOptions AddActionAsync(string name, Func<Task> action) =>
            this.Add(FunctionInfo.Async(
                name, LiteralTypeId.Null,
                async _ => { await action(); return null; }));

        public ScriptOptions AddActionAsync<T1>(string name, Func<T1, Task> action) =>
            this.Add(FunctionInfo.Async(
                name, LiteralTypeId.Null,
                async args => { await action(Argument<T1>(args[0])); return null; },
                TypeOf<T1>()));

        public ScriptOptions AddActionAsync<T1, T2>(string name, Func<T1, T2, Task> action) =>
            this.Add(FunctionInfo.Async(
                name, LiteralTypeId.Null,
                async args => { await action(Argument<T1>(args[0]), Argument<T2>(args[1])); return null; },
                TypeOf<T1>(), TypeOf<T2>()));

        private static LiteralTypeId TypeOf<T>() => LiteralTypeIdResolver.Resolve<T>();

        private static T Argument<T>(object value) =>
            value is double number && NumberConverter.Cast(number, typeof(T)) is T converted
                ? converted
                : (T)value;

        private ScriptOptions Add(FunctionInfo function)
        {
            this.CustomFunctions.Add(function);
            return this;
        }
    }
}
