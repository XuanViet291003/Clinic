using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace ClinicBE.Core.Shared
{
    public static class Utils
    {
        public static void ObjectMapping<SourceType, TargetType>(this TargetType objTarget, SourceType objSource)
        {
            var sourceType = typeof(SourceType);
            foreach (var targetProp in typeof(TargetType).GetProperties())
            {
                var sourceProp = sourceType.GetProperty(targetProp.Name);
                if (sourceProp != null && sourceProp.PropertyType == targetProp.PropertyType && targetProp.GetSetMethod() != null)
                {
                    targetProp.SetValue(objTarget, sourceProp.GetValue(objSource));
                }
            }
        }

        public static void CollectionMapping<SourceType, TargetType>(this IEnumerable<TargetType> targetCollection, IEnumerable<SourceType> sourceCollection)
        {
            var sourceType = typeof(SourceType);
            var targetType = typeof(TargetType);

            var sourceList = sourceCollection.ToList();
            var targetList = targetCollection.ToList();

            var count = Math.Min(sourceList.Count, targetList.Count);

            var matchingProperties = targetType.GetProperties()
                .Select(tp => new { Target = tp, Source = sourceType.GetProperty(tp.Name) })
                .Where(p => p.Source != null &&
                            p.Source.PropertyType == p.Target.PropertyType &&
                            p.Target.GetSetMethod() != null)
                .ToList();

            for (int i = 0; i < count; i++)
            {
                foreach (var prop in matchingProperties)
                {
                    prop.Target.SetValue(targetList[i], prop.Source.GetValue(sourceList[i]));
                }
            }
        }

        public static string CurrentFunctionGetInfo(
            Type type,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int sourceLineNumber = 0)
        {
            string assemblyName = type.Assembly.GetName().Name ?? "UnknownAssembly";
            string fullTypeName = type.FullName ?? "UnknownType";

            return $"{assemblyName}.{fullTypeName}.{memberName} ({filePath}:{sourceLineNumber})";
        }

        public static T GetEnumByValue<T>(int value) where T : struct
        {
            if (!typeof(T).IsEnum)
            {
                throw new ArgumentException("Type T must be an enum.", nameof(T));
            }

            if (Enum.IsDefined(typeof(T), value))
            {
                return (T)Enum.ToObject(typeof(T), value);
            }

            return default(T);
        }

        public static T? GetEnumByName<T>(string name) where T : struct, Enum
        {
            if (Enum.TryParse<T>(name, true, out var result))
            {
                return result;
            }
            return null;
        }

        public static string EnumGetDescription(this Enum value)
        {
            if (value == null) return string.Empty;
            var fieldInfo = value.GetType().GetField(value.ToString());
            if (fieldInfo == null) return value.ToString();
            var attribute = fieldInfo.GetCustomAttribute<DescriptionAttribute>(false);
            return attribute != null ? attribute.Description : value.ToString();
        }
    }
}
