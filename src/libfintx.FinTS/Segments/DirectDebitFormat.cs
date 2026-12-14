/*
 *  This file is part of libfintx.
 *
 *  Copyright (C) 2016 - 2022 Torsten Klinger
 *  E-Mail: torsten.klinger@googlemail.com
 *
 *  This program is free software; you can redistribute it and/or
 *  modify it under the terms of the GNU Lesser General Public
 *  License as published by the Free Software Foundation; either
 *  version 3 of the License, or (at your option) any later version.
 *
 *  This program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 *  GNU Lesser General Public License for more details.
 *
 *  You should have received a copy of the GNU Lesser General Public License
 *  along with this program; if not, write to the Free Software Foundation,
 *  Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.
 */

namespace libfintx.FinTS
{
    /// <summary>
    /// Wahl des Lastschriftformats aus den Bankparametern (HISPAS).
    ///
    /// <para>pain.008.001.02 (ISO-Variante) und pain.008.002.02 (deutsche DK-Variante) sind zwei
    /// Varianten, keine Revisionen. Institute, die die ISO-Variante melden, bekommen sie auch;
    /// alle anderen behalten das bisherige Format.</para>
    /// </summary>
    internal static class DirectDebitFormat
    {
        public const string Pain00800102 = "urn?:iso?:std?:iso?:20022?:tech?:xsd?:pain.008.001.02";
        public const string Pain00800202 = "urn?:iso?:std?:iso?:20022?:tech?:xsd?:pain.008.002.02";

        public static bool UsesIsoFormat(FinTsClient client) => client.HISPAS_Pain008 == 1;

        public static string Urn(FinTsClient client) =>
            UsesIsoFormat(client) ? Pain00800102 : Pain00800202;
    }
}
