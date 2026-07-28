using System;
using System.Collections.Generic;

namespace SharpReports.Css
{
    /// <summary>
    /// Represents computed CSS properties.
    /// </summary>
    public sealed class CssStyle
    {
        private readonly Dictionary<string, string> _properties;

        public CssStyle()
        {
            _properties = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);
        }

        public void Set(string property, string value)
        {
            _properties[property] = value;
        }

        public string Get(string property)
        {
            string value;

            if (_properties.TryGetValue(property, out value))
                return value;

            return null;
        }

        public bool Contains(string property)
        {
            return _properties.ContainsKey(property);
        }

        public IDictionary<string, string> Properties
        {
            get { return _properties; }
        }
    }
}