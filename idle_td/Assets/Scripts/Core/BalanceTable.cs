using System;
using System.Collections.Generic;

namespace IdleTD.Core
{
    /// <summary>
    /// Parsed representation of a CSV balance file.
    /// Rows are accessed by key (first column) or by index.
    /// Values are accessed by column header name.
    /// </summary>
    public class BalanceTable
    {
        private readonly string[] _headers;
        private readonly Dictionary<string, int> _headerIndex;
        private readonly List<string[]> _rows;
        private readonly Dictionary<string, int> _keyIndex;
        private readonly string _fileName;

        public int RowCount => _rows.Count;
        public int ColumnCount => _headers.Length;
        public string FileName => _fileName;
        public IReadOnlyList<string> Headers => _headers;

        public BalanceTable(string fileName, string[] headers, List<string[]> rows)
        {
            _fileName = fileName;
            _headers = headers;
            _rows = rows;

            _headerIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < headers.Length; i++)
                _headerIndex[headers[i]] = i;

            // Index by first column (the key column)
            _keyIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].Length > 0 && !string.IsNullOrEmpty(rows[i][0]))
                    _keyIndex[rows[i][0]] = i;
            }
        }

        /// <summary>
        /// Gets a string value by row key (first column) and column header.
        /// </summary>
        public string GetString(string rowKey, string column)
        {
            if (!_keyIndex.TryGetValue(rowKey, out int rowIdx))
                throw new KeyNotFoundException($"[BalanceTable:{_fileName}] Row key '{rowKey}' not found.");
            if (!_headerIndex.TryGetValue(column, out int colIdx))
                throw new KeyNotFoundException($"[BalanceTable:{_fileName}] Column '{column}' not found.");

            var row = _rows[rowIdx];
            if (colIdx >= row.Length)
                return string.Empty;
            return row[colIdx];
        }

        /// <summary>
        /// Gets a string value by row index and column header.
        /// </summary>
        public string GetString(int rowIndex, string column)
        {
            if (rowIndex < 0 || rowIndex >= _rows.Count)
                throw new IndexOutOfRangeException($"[BalanceTable:{_fileName}] Row index {rowIndex} out of range (0-{_rows.Count - 1}).");
            if (!_headerIndex.TryGetValue(column, out int colIdx))
                throw new KeyNotFoundException($"[BalanceTable:{_fileName}] Column '{column}' not found.");

            var row = _rows[rowIndex];
            if (colIdx >= row.Length)
                return string.Empty;
            return row[colIdx];
        }

        public int GetInt(string rowKey, string column)
        {
            string val = GetString(rowKey, column);
            if (int.TryParse(val, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out int result))
                return result;
            throw new FormatException($"[BalanceTable:{_fileName}] Cannot parse '{val}' as int (row='{rowKey}', col='{column}').");
        }

        public int GetInt(int rowIndex, string column)
        {
            string val = GetString(rowIndex, column);
            if (int.TryParse(val, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out int result))
                return result;
            throw new FormatException($"[BalanceTable:{_fileName}] Cannot parse '{val}' as int (row={rowIndex}, col='{column}').");
        }

        public float GetFloat(string rowKey, string column)
        {
            string val = GetString(rowKey, column);
            if (float.TryParse(val, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out float result))
                return result;
            throw new FormatException($"[BalanceTable:{_fileName}] Cannot parse '{val}' as float (row='{rowKey}', col='{column}').");
        }

        public float GetFloat(int rowIndex, string column)
        {
            string val = GetString(rowIndex, column);
            if (float.TryParse(val, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out float result))
                return result;
            throw new FormatException($"[BalanceTable:{_fileName}] Cannot parse '{val}' as float (row={rowIndex}, col='{column}').");
        }

        public double GetDouble(string rowKey, string column)
        {
            string val = GetString(rowKey, column);
            if (double.TryParse(val, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double result))
                return result;
            throw new FormatException($"[BalanceTable:{_fileName}] Cannot parse '{val}' as double (row='{rowKey}', col='{column}').");
        }

        public double GetDouble(int rowIndex, string column)
        {
            string val = GetString(rowIndex, column);
            if (double.TryParse(val, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double result))
                return result;
            throw new FormatException($"[BalanceTable:{_fileName}] Cannot parse '{val}' as double (row={rowIndex}, col='{column}').");
        }

        public bool GetBool(string rowKey, string column)
        {
            string val = GetString(rowKey, column).ToLowerInvariant().Trim();
            return val == "true" || val == "1" || val == "yes";
        }

        public bool GetBool(int rowIndex, string column)
        {
            string val = GetString(rowIndex, column).ToLowerInvariant().Trim();
            return val == "true" || val == "1" || val == "yes";
        }

        /// <summary>
        /// Returns true if a row with the given key exists.
        /// </summary>
        public bool HasRow(string rowKey)
        {
            return _keyIndex.ContainsKey(rowKey);
        }

        /// <summary>
        /// Returns true if a column with the given header exists.
        /// </summary>
        public bool HasColumn(string column)
        {
            return _headerIndex.ContainsKey(column);
        }

        /// <summary>
        /// Returns all row keys (first column values).
        /// </summary>
        public IEnumerable<string> GetAllRowKeys()
        {
            return _keyIndex.Keys;
        }
    }
}
