using System;
using System.Collections.Generic;
using System.Text;

namespace BigDataCorp.DesafioBatch.Formatting {
    public static class DateFormatter {
        public static string Format(string? value) {
            if(string.IsNullOrWhiteSpace(value)) {
                return string.Empty;
            }

            if(!DateOnly.TryParse(value, out var date)) {
                return string.Empty;
            }

            return date.ToString("yyyy-MM-dd");
        }
    }
}
