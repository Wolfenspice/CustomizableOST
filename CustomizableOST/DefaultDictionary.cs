// Copyright(C) 2026
// 
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.

using System;
using System.Collections.Generic;

namespace Wolfenspice.CustomizableOST {
    /// <summary>
    /// Dictionary type that creates a default value if the key does not exist
    /// in the dictionary when requested.
    /// </summary>
    /// <typeparam name="TKey">Key type.</typeparam>
    /// <typeparam name="TValue">Value type.</typeparam>
    public class DefaultDictionary<TKey, TValue> : Dictionary<TKey, TValue> {

        /// <summary>
        /// Default factory function used to construct values if the
        /// key is not present in the dictionary.
        /// </summary>
        private readonly Func<TValue> defaultFactory;

        /// <summary>
        /// Constructs a <see cref="DefaultDictionary{TKey, TValue}"/> using new()
        /// for the <see cref="TValue"/> as the default factory.
        /// </summary>
        public DefaultDictionary() : this(Activator.CreateInstance<TValue>) { }

        /// <summary>
        /// Constructs a <see cref="DefaultDictionary{TKey, TValue}"/> using the
        /// provided default factory to construct elements.
        /// </summary>
        /// <param name="defaultFactory">Factory to use to construct elements.</param>
        public DefaultDictionary(Func<TValue> defaultFactory) {
            this.defaultFactory = defaultFactory;
        }

        /// <summary>
        /// Gets the value associated with the provided key. If the key does
        /// not exist in the dictionary, uses the factory to construct a
        /// new element.
        /// </summary>
        /// <param name="key">Requested key.</param>
        /// <returns>New value or existing value associated with the key.</returns>
        public new TValue this[TKey key] {
            get {
                if (!TryGetValue(key, out TValue val)) {
                    val = defaultFactory();
                    Add(key, val);
                }
                return val;
            }
            set { base[key] = value; }
        }
    }

}
