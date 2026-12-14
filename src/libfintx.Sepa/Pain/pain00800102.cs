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

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using libfintx.Sepa.Helper;

namespace libfintx.Sepa
{
    /// <summary>
    /// SEPA-Basislastschrift im Format pain.008.001.02 (ISO-Variante).
    ///
    /// <para>Die Nummerierung ist kein Alter: pain.008.002.02 ist die deutsche DK-Variante,
    /// pain.008.001.02 die ISO-Variante - beide in Revision 02. Die Sparkasse fuehrt in ihren
    /// Parametern (HISPAS) nur die ISO-Varianten pain.008.001.02 und pain.008.001.08; die
    /// DK-Variante wird nicht mehr angeboten.</para>
    ///
    /// <para>HKDSE und HKDME senden weiterhin Version 1 - die Bank kennt keine hoehere und
    /// beantwortet Version 3 mit 3110 (Segment unbekannt).</para>
    /// </summary>
    public static class pain00800102
    {
        public static string Create(string Accountholder, string AccountholderIBAN, string AccountholderBIC,
            string Payer, string PayerIBAN, string PayerBIC, decimal Amount, string Usage, DateTime SettlementDate,
            string MandateNumber, DateTime MandateDate, string CeditorIDNumber, string EndToEndId = null)
        {
            var rnd = Guid.NewGuid().ToString("N");
            var messageId = ("libfintx-" + rnd).Substring(0, Math.Min(35, 9 + rnd.Length));
            // PmtInfId ist auf 35 Zeichen begrenzt - mit dem Zusatz "-P1" muss der Teil davor kuerzer sein.
            var pmtInfId = (messageId + "-P1");
            if (pmtInfId.Length > 35) pmtInfId = pmtInfId.Substring(pmtInfId.Length - 35);
            var created = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            var amount = Amount.ToString("F2", CultureInfo.InvariantCulture);

            var sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.Append("<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:pain.008.001.02\">");
            sb.Append("<CstmrDrctDbtInitn>");
            sb.Append("<GrpHdr>");
            sb.Append("<MsgId>").Append(SepaHelper.Escape(messageId)).Append("</MsgId>");
            sb.Append("<CreDtTm>").Append(created).Append("</CreDtTm>");
            sb.Append("<NbOfTxs>1</NbOfTxs>");
            sb.Append("<CtrlSum>").Append(amount).Append("</CtrlSum>");
            sb.Append("<InitgPty><Nm>").Append(SepaHelper.Escape(Accountholder)).Append("</Nm></InitgPty>");
            sb.Append("</GrpHdr>");
            sb.Append("<PmtInf>");
            sb.Append("<PmtInfId>").Append(SepaHelper.Escape(pmtInfId)).Append("</PmtInfId>");
            sb.Append("<PmtMtd>DD</PmtMtd>");
            sb.Append("<BtchBookg>true</BtchBookg>");
            sb.Append("<NbOfTxs>1</NbOfTxs>");
            sb.Append("<CtrlSum>").Append(amount).Append("</CtrlSum>");
            sb.Append("<PmtTpInf><SvcLvl><Cd>SEPA</Cd></SvcLvl><LclInstrm><Cd>CORE</Cd></LclInstrm><SeqTp>OOFF</SeqTp></PmtTpInf>");
            sb.Append("<ReqdColltnDt>").Append(SettlementDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).Append("</ReqdColltnDt>");
            sb.Append("<Cdtr><Nm>").Append(SepaHelper.Escape(Accountholder)).Append("</Nm></Cdtr>");
            sb.Append("<CdtrAcct><Id><IBAN>").Append(AccountholderIBAN).Append("</IBAN></Id></CdtrAcct>");
            sb.Append("<CdtrAgt><FinInstnId><Othr><Id>NOTPROVIDED</Id></Othr></FinInstnId></CdtrAgt>");
            sb.Append("<ChrgBr>SLEV</ChrgBr>");
            sb.Append("<CdtrSchmeId><Id><PrvtId><Othr><Id>").Append(SepaHelper.Escape(CeditorIDNumber))
              .Append("</Id><SchmeNm><Prtry>SEPA</Prtry></SchmeNm></Othr></PrvtId></Id></CdtrSchmeId>");
            sb.Append("<DrctDbtTxInf>");
            sb.Append("<PmtId><EndToEndId>")
              .Append(string.IsNullOrWhiteSpace(EndToEndId) ? "NOTPROVIDED" : SepaHelper.Escape(EndToEndId))
              .Append("</EndToEndId></PmtId>");
            sb.Append("<InstdAmt Ccy=\"EUR\">").Append(amount).Append("</InstdAmt>");
            sb.Append("<DrctDbtTx><MndtRltdInf><MndtId>").Append(SepaHelper.Escape(MandateNumber))
              .Append("</MndtId><DtOfSgntr>").Append(MandateDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
              .Append("</DtOfSgntr></MndtRltdInf></DrctDbtTx>");
            sb.Append("<DbtrAgt><FinInstnId><Othr><Id>NOTPROVIDED</Id></Othr></FinInstnId></DbtrAgt>");
            sb.Append("<Dbtr><Nm>").Append(SepaHelper.Escape(Payer)).Append("</Nm></Dbtr>");
            sb.Append("<DbtrAcct><Id><IBAN>").Append(PayerIBAN).Append("</IBAN></Id></DbtrAcct>");
            sb.Append("<RmtInf><Ustrd>").Append(SepaHelper.Escape(Usage)).Append("</Ustrd></RmtInf>");
            sb.Append("</DrctDbtTxInf>");
            sb.Append("</PmtInf>");
            sb.Append("</CstmrDrctDbtInitn>");
            sb.Append("</Document>'");

            return sb.ToString();
        }

        /// <summary>
        /// Sammellastschrift im Format pain.008.001.02: ein PmtInf-Block mit mehreren
        /// DrctDbtTxInf-Eintraegen - das, was HKDME (Version 1) erwartet. Die Glaeubigerkennung
        /// steht auch hier auf PmtInf-Ebene.
        /// </summary>
        public static string Create(string Accountholder, string AccountholderIBAN, string AccountholderBIC,
            DateTime SettlementDate, List<Pain00800202CcData> PainData, string NumberofTransactions, decimal TotalAmount)
        {
            var rnd = Guid.NewGuid().ToString("N");
            var messageId = ("libfintx-" + rnd).Substring(0, Math.Min(35, 9 + rnd.Length));
            var pmtInfId = messageId + "-P1";
            if (pmtInfId.Length > 35) pmtInfId = pmtInfId.Substring(pmtInfId.Length - 35);
            var created = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            var total = TotalAmount.ToString("F2", CultureInfo.InvariantCulture);
            var creditorId = PainData.FirstOrDefault()?.CeditorIdNumber ?? string.Empty;

            var sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.Append("<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:pain.008.001.02\">");
            sb.Append("<CstmrDrctDbtInitn>");
            sb.Append("<GrpHdr>");
            sb.Append("<MsgId>").Append(SepaHelper.Escape(messageId)).Append("</MsgId>");
            sb.Append("<CreDtTm>").Append(created).Append("</CreDtTm>");
            sb.Append("<NbOfTxs>").Append(NumberofTransactions).Append("</NbOfTxs>");
            sb.Append("<CtrlSum>").Append(total).Append("</CtrlSum>");
            sb.Append("<InitgPty><Nm>").Append(SepaHelper.Escape(Accountholder)).Append("</Nm></InitgPty>");
            sb.Append("</GrpHdr>");
            sb.Append("<PmtInf>");
            sb.Append("<PmtInfId>").Append(SepaHelper.Escape(pmtInfId)).Append("</PmtInfId>");
            sb.Append("<PmtMtd>DD</PmtMtd>");
            sb.Append("<BtchBookg>true</BtchBookg>");
            sb.Append("<NbOfTxs>").Append(NumberofTransactions).Append("</NbOfTxs>");
            sb.Append("<CtrlSum>").Append(total).Append("</CtrlSum>");
            sb.Append("<PmtTpInf><SvcLvl><Cd>SEPA</Cd></SvcLvl><LclInstrm><Cd>CORE</Cd></LclInstrm><SeqTp>OOFF</SeqTp></PmtTpInf>");
            sb.Append("<ReqdColltnDt>").Append(SettlementDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).Append("</ReqdColltnDt>");
            sb.Append("<Cdtr><Nm>").Append(SepaHelper.Escape(Accountholder)).Append("</Nm></Cdtr>");
            sb.Append("<CdtrAcct><Id><IBAN>").Append(AccountholderIBAN).Append("</IBAN></Id></CdtrAcct>");
            sb.Append("<CdtrAgt><FinInstnId><Othr><Id>NOTPROVIDED</Id></Othr></FinInstnId></CdtrAgt>");
            sb.Append("<ChrgBr>SLEV</ChrgBr>");
            sb.Append("<CdtrSchmeId><Id><PrvtId><Othr><Id>").Append(SepaHelper.Escape(creditorId))
              .Append("</Id><SchmeNm><Prtry>SEPA</Prtry></SchmeNm></Othr></PrvtId></Id></CdtrSchmeId>");

            foreach (var transaction in PainData)
            {
                sb.Append("<DrctDbtTxInf>");
                sb.Append("<PmtId><EndToEndId>").Append("NOTPROVIDED").Append("</EndToEndId></PmtId>");
                sb.Append("<InstdAmt Ccy=\"EUR\">").Append(transaction.Amount.ToString("F2", CultureInfo.InvariantCulture)).Append("</InstdAmt>");
                sb.Append("<DrctDbtTx><MndtRltdInf><MndtId>").Append(SepaHelper.Escape(transaction.MandateNumber))
                  .Append("</MndtId><DtOfSgntr>").Append(transaction.MandateDate)
                  .Append("</DtOfSgntr></MndtRltdInf></DrctDbtTx>");
                sb.Append("<DbtrAgt><FinInstnId><Othr><Id>NOTPROVIDED</Id></Othr></FinInstnId></DbtrAgt>");
                sb.Append("<Dbtr><Nm>").Append(SepaHelper.Escape(transaction.Payer)).Append("</Nm></Dbtr>");
                sb.Append("<DbtrAcct><Id><IBAN>").Append(transaction.PayerIban).Append("</IBAN></Id></DbtrAcct>");
                sb.Append("<RmtInf><Ustrd>").Append(SepaHelper.Escape(transaction.Usage)).Append("</Ustrd></RmtInf>");
                sb.Append("</DrctDbtTxInf>");
            }

            sb.Append("</PmtInf>");
            sb.Append("</CstmrDrctDbtInitn>");
            sb.Append("</Document>'");

            return sb.ToString();
        }
    }
}
