#nullable enable
using System;

namespace XRechnung.NET.Model
{
    /// <summary>
    /// BT-81 Payment means type code: how the payment is expected to be or has been settled.
    /// The values are the codes of the UNTDID 4461 list as used by XRechnung (83 entries);
    /// each member has the same number as its code. Use <see cref="PaymentMeansTypeExtensions.ToCode"/> to get the text written in the XML.
    /// <see href="https://www.xrepository.de/api/xrepository/urn:xoev-de:xrechnung:codeliste:untdid.4461_3:technischerBestandteilGenericode">XRechnung code list UNTDID 4461</see>.
    /// In Germany the usual ones are <see cref="SepaCreditTransfer"/> (58), <see cref="CreditTransfer"/> (30, outside SEPA),
    /// <see cref="SepaDirectDebit"/> (59) and <see cref="BankCard"/> (48).
    /// </summary>
    public enum PaymentMeansType
    {
        /// <summary>1 Instrument not defined.</summary>
        InstrumentNotDefined = 1,
        /// <summary>2 Automated clearing house credit.</summary>
        AutomatedClearingHouseCredit = 2,
        /// <summary>3 Automated clearing house debit.</summary>
        AutomatedClearingHouseDebit = 3,
        /// <summary>4 ACH demand debit reversal.</summary>
        AchDemandDebitReversal = 4,
        /// <summary>5 ACH demand credit reversal.</summary>
        AchDemandCreditReversal = 5,
        /// <summary>6 ACH demand credit.</summary>
        AchDemandCredit = 6,
        /// <summary>7 ACH demand debit.</summary>
        AchDemandDebit = 7,
        /// <summary>8 Hold.</summary>
        Hold = 8,
        /// <summary>9 National or regional clearing.</summary>
        NationalOrRegionalClearing = 9,
        /// <summary>10 In cash.</summary>
        InCash = 10,
        /// <summary>11 ACH savings credit reversal.</summary>
        AchSavingsCreditReversal = 11,
        /// <summary>12 ACH savings debit reversal.</summary>
        AchSavingsDebitReversal = 12,
        /// <summary>13 ACH savings credit.</summary>
        AchSavingsCredit = 13,
        /// <summary>14 ACH savings debit.</summary>
        AchSavingsDebit = 14,
        /// <summary>15 Bookentry credit.</summary>
        BookentryCredit = 15,
        /// <summary>16 Bookentry debit.</summary>
        BookentryDebit = 16,
        /// <summary>17 ACH demand cash concentration/disbursement (CCD) credit.</summary>
        AchDemandCcdCredit = 17,
        /// <summary>18 ACH demand cash concentration/disbursement (CCD) debit.</summary>
        AchDemandCcdDebit = 18,
        /// <summary>19 ACH demand corporate trade payment (CTP) credit.</summary>
        AchDemandCtpCredit = 19,
        /// <summary>20 Cheque.</summary>
        Cheque = 20,
        /// <summary>21 Banker's draft.</summary>
        BankersDraft = 21,
        /// <summary>22 Certified banker's draft.</summary>
        CertifiedBankersDraft = 22,
        /// <summary>23 Bank cheque (issued by a banking or similar establishment).</summary>
        BankCheque = 23,
        /// <summary>24 Bill of exchange awaiting acceptance.</summary>
        BillOfExchangeAwaitingAcceptance = 24,
        /// <summary>25 Certified cheque.</summary>
        CertifiedCheque = 25,
        /// <summary>26 Local cheque.</summary>
        LocalCheque = 26,
        /// <summary>27 ACH demand corporate trade payment (CTP) debit.</summary>
        AchDemandCtpDebit = 27,
        /// <summary>28 ACH demand corporate trade exchange (CTX) credit.</summary>
        AchDemandCtxCredit = 28,
        /// <summary>29 ACH demand corporate trade exchange (CTX) debit.</summary>
        AchDemandCtxDebit = 29,
        /// <summary>30 Credit transfer.</summary>
        CreditTransfer = 30,
        /// <summary>31 Debit transfer.</summary>
        DebitTransfer = 31,
        /// <summary>32 ACH demand cash concentration/disbursement plus (CCD+) credit.</summary>
        AchDemandCcdPlusCredit = 32,
        /// <summary>33 ACH demand cash concentration/disbursement plus (CCD+) debit.</summary>
        AchDemandCcdPlusDebit = 33,
        /// <summary>34 ACH prearranged payment and deposit (PPD).</summary>
        AchPrearrangedPaymentAndDeposit = 34,
        /// <summary>35 ACH savings cash concentration/disbursement (CCD) credit.</summary>
        AchSavingsCcdCredit = 35,
        /// <summary>36 ACH savings cash concentration/disbursement (CCD) debit.</summary>
        AchSavingsCcdDebit = 36,
        /// <summary>37 ACH savings corporate trade payment (CTP) credit.</summary>
        AchSavingsCtpCredit = 37,
        /// <summary>38 ACH savings corporate trade payment (CTP) debit.</summary>
        AchSavingsCtpDebit = 38,
        /// <summary>39 ACH savings corporate trade exchange (CTX) credit.</summary>
        AchSavingsCtxCredit = 39,
        /// <summary>40 ACH savings corporate trade exchange (CTX) debit.</summary>
        AchSavingsCtxDebit = 40,
        /// <summary>41 ACH savings cash concentration/disbursement plus (CCD+) credit.</summary>
        AchSavingsCcdPlusCredit = 41,
        /// <summary>42 Payment to bank account.</summary>
        PaymentToBankAccount = 42,
        /// <summary>43 ACH savings cash concentration/disbursement plus (CCD+) debit.</summary>
        AchSavingsCcdPlusDebit = 43,
        /// <summary>44 Accepted bill of exchange.</summary>
        AcceptedBillOfExchange = 44,
        /// <summary>45 Referenced home-banking credit transfer.</summary>
        ReferencedHomeBankingCreditTransfer = 45,
        /// <summary>46 Interbank debit transfer.</summary>
        InterbankDebitTransfer = 46,
        /// <summary>47 Home-banking debit transfer.</summary>
        HomeBankingDebitTransfer = 47,
        /// <summary>48 Bank card.</summary>
        BankCard = 48,
        /// <summary>49 Direct debit.</summary>
        DirectDebit = 49,
        /// <summary>50 Payment by postgiro.</summary>
        PaymentByPostgiro = 50,
        /// <summary>51 FR, norme 6 97-Telereglement CFONB (French Organisation for Banking Standards) - Option A.</summary>
        FrTelereglementCfonbOptionA = 51,
        /// <summary>52 Urgent commercial payment.</summary>
        UrgentCommercialPayment = 52,
        /// <summary>53 Urgent Treasury Payment.</summary>
        UrgentTreasuryPayment = 53,
        /// <summary>54 Credit card.</summary>
        CreditCard = 54,
        /// <summary>55 Debit card.</summary>
        DebitCard = 55,
        /// <summary>56 Bankgiro.</summary>
        Bankgiro = 56,
        /// <summary>57 Standing agreement.</summary>
        StandingAgreement = 57,
        /// <summary>58 SEPA credit transfer.</summary>
        SepaCreditTransfer = 58,
        /// <summary>59 SEPA direct debit.</summary>
        SepaDirectDebit = 59,
        /// <summary>60 Promissory note.</summary>
        PromissoryNote = 60,
        /// <summary>61 Promissory note signed by the debtor.</summary>
        PromissoryNoteSignedByDebtor = 61,
        /// <summary>62 Promissory note signed by the debtor and endorsed by a bank.</summary>
        PromissoryNoteSignedByDebtorEndorsedByBank = 62,
        /// <summary>63 Promissory note signed by the debtor and endorsed by a third party.</summary>
        PromissoryNoteSignedByDebtorEndorsedByThirdParty = 63,
        /// <summary>64 Promissory note signed by a bank.</summary>
        PromissoryNoteSignedByBank = 64,
        /// <summary>65 Promissory note signed by a bank and endorsed by another bank.</summary>
        PromissoryNoteSignedByBankEndorsedByAnotherBank = 65,
        /// <summary>66 Promissory note signed by a third party.</summary>
        PromissoryNoteSignedByThirdParty = 66,
        /// <summary>67 Promissory note signed by a third party and endorsed by a bank.</summary>
        PromissoryNoteSignedByThirdPartyEndorsedByBank = 67,
        /// <summary>68 Online payment service.</summary>
        OnlinePaymentService = 68,
        /// <summary>69 Transfer Advice.</summary>
        TransferAdvice = 69,
        /// <summary>70 Bill drawn by the creditor on the debtor.</summary>
        BillDrawnByCreditorOnDebtor = 70,
        /// <summary>74 Bill drawn by the creditor on a bank.</summary>
        BillDrawnByCreditorOnBank = 74,
        /// <summary>75 Bill drawn by the creditor, endorsed by another bank.</summary>
        BillDrawnByCreditorEndorsedByAnotherBank = 75,
        /// <summary>76 Bill drawn by the creditor on a bank and endorsed by a third party.</summary>
        BillDrawnByCreditorOnBankEndorsedByThirdParty = 76,
        /// <summary>77 Bill drawn by the creditor on a third party.</summary>
        BillDrawnByCreditorOnThirdParty = 77,
        /// <summary>78 Bill drawn by creditor on third party, accepted and endorsed by bank.</summary>
        BillDrawnByCreditorOnThirdPartyAcceptedAndEndorsedByBank = 78,
        /// <summary>91 Not transferable banker's draft.</summary>
        NotTransferableBankersDraft = 91,
        /// <summary>92 Not transferable local cheque.</summary>
        NotTransferableLocalCheque = 92,
        /// <summary>93 Reference giro.</summary>
        ReferenceGiro = 93,
        /// <summary>94 Urgent giro.</summary>
        UrgentGiro = 94,
        /// <summary>95 Free format giro.</summary>
        FreeFormatGiro = 95,
        /// <summary>96 Requested method for payment was not used.</summary>
        RequestedMethodNotUsed = 96,
        /// <summary>97 Clearing between partners.</summary>
        ClearingBetweenPartners = 97,
        /// <summary>ZZZ Mutually defined. Written as "ZZZ" in the XML.</summary>
        MutuallyDefined = 999,
    }

    public static class PaymentMeansTypeExtensions
    {
        /// <summary>The code as written in the XML, e.g. "58". <see cref="PaymentMeansType.MutuallyDefined"/> gives "ZZZ".</summary>
        public static string ToCode(this PaymentMeansType type) =>
            type == PaymentMeansType.MutuallyDefined ? "ZZZ" : ((int)type).ToString();
    }
}