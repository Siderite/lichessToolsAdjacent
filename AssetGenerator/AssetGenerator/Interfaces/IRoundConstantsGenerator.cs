using System;
using System.Collections.Generic;
using System.Text;

namespace AssetGenerator.Interfaces
{
    /// <summary>
    /// Generates the Lichess round tag/class CSS classes
    /// </summary>
    public interface IRoundConstantsGenerator
    {
        /// <summary>
        /// Generates the Lichess round tag/class CSS classes
        /// </summary>
        /// <returns></returns>
        Task Generate();
    }
}
