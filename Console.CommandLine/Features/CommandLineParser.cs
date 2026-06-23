namespace Console.CommandLine.Features
{
    using System;
    using System.Collections;
    using System.Globalization;
    using System.Reflection;

    public static class CommandLineParser
    {
        public static T Parse<T>(string[] args)
            where T : new()
        {
            if (args.Any(IsHelpArgument))
            {
                PrintHelp<T>();
                Environment.Exit(0);
            }

            var result = new T();

            var options = typeof(T)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => new
                {
                    Property = p,
                    Attribute = p.GetCustomAttribute<CommandLineOptionAttribute>()
                })
                .Where(x => x.Attribute != null)
                .ToDictionary(
                    x => x.Attribute!.Name,
                    x => (x.Property, x.Attribute!),
                    StringComparer.OrdinalIgnoreCase);

            foreach (var arg in args)
            {
                if (arg.StartsWith("/"))
                {
                    ParseSwitch(arg, options, result);
                    continue;
                }

                if (arg.StartsWith("--"))
                {
                    ParseAssignment(arg, options, result);
                    continue;
                }

                throw new ArgumentException(
                    $"Ungültiges Argument '{arg}'.");
            }

            ValidateRequiredParameters(options, result);

            return result;
        }

        private static bool IsHelpArgument(string arg)
        {
            return arg.Equals("/h", StringComparison.OrdinalIgnoreCase)
                   || arg.Equals("/?", StringComparison.OrdinalIgnoreCase);
        }

        private static void ParseSwitch<T>(
            string arg,
            Dictionary<string,
                (PropertyInfo Property,
                 CommandLineOptionAttribute Attribute)> options,
            T target)
        {
            var name = arg[1..];

            if (!options.TryGetValue(name, out var info))
            {
                throw new ArgumentException(
                    $"Unbekannte Option '{arg}'.");
            }

            if (info.Property.PropertyType != typeof(bool))
            {
                throw new ArgumentException(
                    $"Option '{arg}' muss vom Typ bool sein.");
            }

            info.Property.SetValue(target, true);
        }

        private static void ParseAssignment<T>(
            string arg,
            Dictionary<string,
                (PropertyInfo Property,
                 CommandLineOptionAttribute Attribute)> options,
            T target)
        {
            var assignment = arg[2..];

            var split = assignment.Split('=', 2);

            if (split.Length != 2)
            {
                throw new ArgumentException(
                    $"Ungültige Syntax '{arg}'. Erwartet: --name=wert");
            }

            var name = split[0];
            var value = split[1];

            if (!options.TryGetValue(name, out var info))
            {
                throw new ArgumentException(
                    $"Unbekannter Parameter '{name}'.");
            }

            var converted =
                ConvertToType(value, info.Property.PropertyType);

            info.Property.SetValue(target, converted);
        }

        private static void ValidateRequiredParameters<T>(
            Dictionary<string,
                (PropertyInfo Property,
                 CommandLineOptionAttribute Attribute)> options,
            T instance)
        {
            foreach (var option in options.Values)
            {
                if (!option.Attribute.Required)
                    continue;

                var value = option.Property.GetValue(instance);

                bool missing =
                    value == null
                    || value is string s &&
                       string.IsNullOrWhiteSpace(s);

                if (missing)
                {
                    throw new ArgumentException(
                        $"Pflichtparameter '--{option.Attribute.Name}' fehlt.");
                }
            }
        }

        private static object? ConvertToType(
            string value,
            Type type)
        {
            var nullableType =
                Nullable.GetUnderlyingType(type);

            if (nullableType != null)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return null;

                return ConvertToType(value, nullableType);
            }

            if (IsListType(type))
            {
                return ParseList(value, type);
            }

            if (type == typeof(string))
                return value;

            if (type == typeof(bool))
                return bool.Parse(value);

            if (type == typeof(int))
                return int.Parse(
                    value,
                    CultureInfo.InvariantCulture);

            if (type == typeof(long))
                return long.Parse(
                    value,
                    CultureInfo.InvariantCulture);

            if (type == typeof(double))
                return double.Parse(
                    value,
                    CultureInfo.InvariantCulture);

            if (type == typeof(decimal))
                return decimal.Parse(
                    value,
                    CultureInfo.InvariantCulture);

            if (type == typeof(DateTime))
                return DateTime.Parse(
                    value,
                    CultureInfo.InvariantCulture);

            if (type == typeof(TimeSpan))
                return TimeSpan.Parse(
                    value,
                    CultureInfo.InvariantCulture);

            if (type == typeof(Guid))
                return Guid.Parse(value);

            if (type.IsEnum)
            {
                return Enum.Parse(
                    type,
                    value,
                    ignoreCase: true);
            }

            return Convert.ChangeType(
                value,
                type,
                CultureInfo.InvariantCulture);
        }

        private static bool IsListType(Type type)
        {
            return type.IsGenericType &&
                   type.GetGenericTypeDefinition() == typeof(List<>);
        }

        private static object ParseList(
            string value,
            Type listType)
        {
            var itemType =
                listType.GetGenericArguments()[0];

            var list =
                (IList)Activator.CreateInstance(
                    typeof(List<>).MakeGenericType(itemType))!;

            foreach (var item in value.Split(
                         ',',
                         StringSplitOptions.TrimEntries |
                         StringSplitOptions.RemoveEmptyEntries))
            {
                list.Add(
                    ConvertToType(item, itemType)!);
            }

            return list;
        }

        public static void PrintHelp<T>()
        {
            Console.WriteLine();
            Console.WriteLine($"Verwendung: {AppDomain.CurrentDomain.FriendlyName}");
            Console.WriteLine();
            Console.WriteLine("Verfügbare Parameter:");
            Console.WriteLine();

            foreach (var property in typeof(T)
                         .GetProperties())
            {
                var option =
                    property.GetCustomAttribute<CommandLineOptionAttribute>();

                if (option == null)
                    continue;

                string syntax;

                if (property.PropertyType == typeof(bool))
                {
                    syntax = $"/{option.Name}";
                }
                else
                {
                    syntax = $"--{option.Name}={BuildTypeDescription(property.PropertyType)}";
                }

                if (option.Required)
                {
                    syntax += " [Pflicht]";
                }

                Console.WriteLine($"{syntax,-45} {option.HelpText}");
            }

            Console.WriteLine();
            Console.WriteLine("/h oder /? zeigt diese Hilfe an.");
            Console.WriteLine();
        }

        private static string BuildTypeDescription(Type type)
        {
            var nullable =
                Nullable.GetUnderlyingType(type);

            if (nullable != null)
            {
                return BuildTypeDescription(nullable) + "?";
            }

            if (IsListType(type))
            {
                var itemType =
                    type.GetGenericArguments()[0];

                return $"<{GetFriendlyName(itemType)},...>";
            }

            if (type.IsEnum)
            {
                return "<" +
                       string.Join(
                           "|",
                           Enum.GetNames(type))
                       + ">";
            }

            return $"<{GetFriendlyName(type)}>";
        }

        private static string GetFriendlyName(Type type)
        {
            if (type == typeof(string))
                return "String";

            if (type == typeof(bool))
                return "Boolean";

            if (type == typeof(int))
                return "Int32";

            if (type == typeof(long))
                return "Int64";

            if (type == typeof(double))
                return "Double";

            if (type == typeof(decimal))
                return "Decimal";

            if (type == typeof(DateTime))
                return "DateTime";

            if (type == typeof(TimeSpan))
                return "TimeSpan";

            if (type == typeof(Guid))
                return "Guid";

            if (type.IsEnum)
                return type.Name;

            return type.Name;
        }
    }
}
