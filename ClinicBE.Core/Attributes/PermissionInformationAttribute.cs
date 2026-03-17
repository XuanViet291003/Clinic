namespace ClinicBE.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class PermissionInformationAttribute : Attribute
    {
        public PermissionInformationAttribute(string name, string parentCode = "")
        {
            Name = name;
            ParentCode = parentCode;
        }
        public string Name { get; set; } = string.Empty;
        public string ParentCode { get; set; } = string.Empty;
    }
}
