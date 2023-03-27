using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
 // ERROR: Not supported in C#: OptionDeclaration
namespace DS7Cart
{
	static public class BarcodeUtil
	{
// **********************************************************************
// *
// *  Copyright 2003  SPX Corp.
// *  All rights reserved
// *
// *  File:       BarcodeUtil.bas
// *  Project:    MFS II Cart
// *  Coded by:   Bill Welch
// *
// *  Overview:
// *  This module contains code & data used in handling barcode strings scanned
// *  in to use as PartIds (Build #'s) or Model #s to use in selecting sequences.
// *
// **********************************************************************


		public const short BARCODE_MAX_MASKS = 10;
		public const short BARCODE_MAX_MASK_WIDTH = 50;

		public enum BarcodeTypes
		{
			BARCODE_TYPE_PARTID = 0,
			BARCODE_TYPE_MODEL = 1
		}

		public struct BarcodeCfgType
		{
			public bool PartID_Ena;
			public short PartID_MinLen;
			[VBFixedArray(BarcodeUtil.BARCODE_MAX_MASKS)]
			public string[] PartID_Masks;
			public bool Model_Ena;
			public short Model_MinLen;
			[VBFixedArray(BarcodeUtil.BARCODE_MAX_MASKS)]
			public string[] Model_Masks;
				// Barcode type to check first
			public short FirstTypeToCheck;
				// If True, scanned-in PartIds & Models are auto-accepted
			public bool bAutoAccept;
			// i.e. it's not necessary to press 'OK'

			
			public void Initialize()
			{
				PartID_Masks = new string[BarcodeUtil.BARCODE_MAX_MASKS + 1];
				Model_Masks = new string[BarcodeUtil.BARCODE_MAX_MASKS + 1];
			}
		}

		const string ANY_ALPHA = "a";
		const string ANY_NUMERIC = "n";
		const string ANY_CHAR = "*";
		const string ALPHA_CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
		const string NUMBERS = "0123456789";


		public static bool CheckBarcode(ref string sBarcode, ref short Typ)
		{
			bool functionReturnValue = false;

			short j = 0;
			short i = 0;
			short t = 0;
			short SLen = 0;
			short MLen = 0;
			short CurrType = 0;
			short nToCheck = 0;


			var _with1 = CartConfig.GenCfg.BarcodeCfg;

			CurrType = _with1.FirstTypeToCheck;
			SLen = Convert.ToInt16(Strings.Len(sBarcode));

			for (t = 1; t <= 2; t++) {
				switch (CurrType) {

					case (int)BarcodeTypes.BARCODE_TYPE_PARTID:

						if (_with1.PartID_Ena) {
							if (SLen >= _with1.PartID_MinLen) {
								for (i = 1; i <= BARCODE_MAX_MASKS; i++) {
									MLen = Convert.ToInt16(Strings.Len(_with1.PartID_Masks[i].ToString()));
									if (MLen == 0)
										//goto NextMask1;

									// # of chars to check is Minimum of Barcode len & Mask len
									//
									if (SLen > MLen)
										nToCheck = MLen;
									else
										nToCheck = SLen;

									for (j = 1; j <= nToCheck; j++) {
                                        string value=Strings.Mid(sBarcode, j, 1);
                                        string str = Strings.Mid(_with1.PartID_Masks[i].ToString(), j, 1);
                                        if (!CheckCharAgainstMask(ref str, ref value)) { }
											//goto NextMask1;
									}

									// If we get here, barcode matched up with a mask
									//
									Typ = Convert.ToInt16(BarcodeTypes.BARCODE_TYPE_PARTID);
									functionReturnValue = true;
									return functionReturnValue;
									//NextMask1:
								}
							}
						}
						break;


					case (short)BarcodeTypes.BARCODE_TYPE_MODEL:

						if (_with1.Model_Ena) {
							if (SLen >= _with1.Model_MinLen) {
								for (i = 1; i <= BARCODE_MAX_MASKS; i++) {
									MLen = (short)Strings.Len(_with1.Model_Masks[i]);
                                    if (MLen == 0)
                                    {
                                    }
										//goto NextMask2;

									// # of chars to check is Minimum of Barcode len & Mask len
									//
									if (SLen > MLen)
										nToCheck = MLen;
									else
										nToCheck = SLen;

									for (j = 1; j <= nToCheck; j++) {
                                        string value=Strings.Mid(sBarcode, j, 1);
                                        string val=Strings.Mid(_with1.Model_Masks[i], j, 1);
                                        if (!CheckCharAgainstMask(ref val, ref value))
                                        {
                                        }
											//goto NextMask2;
									}

									// If we get here, barcode matched up with a mask
									//
									Typ = Convert.ToInt16(BarcodeTypes.BARCODE_TYPE_MODEL);
									functionReturnValue = true;
									return functionReturnValue;
									//NextMask2:
                                    //continue;
								}
							}
						}
						break;

					default:
						break;

				}

				// Switch to check for the next type of barcode
				//
				if (CurrType == Convert.ToInt32(BarcodeTypes.BARCODE_TYPE_PARTID))
					CurrType = (int)BarcodeTypes.BARCODE_TYPE_MODEL;
				else
					CurrType = (int)BarcodeTypes.BARCODE_TYPE_PARTID;

			}



			// If we get here, barcode is not valid.
			// (Either no barcoding enabled, or barcode doesn't match any active mask
			//
			functionReturnValue = false;
			return functionReturnValue;


		}

		private static bool CheckCharAgainstMask(ref string sMaskChar, ref string sBarcodeChar)
		{
			bool functionReturnValue = false;

			if (sMaskChar == ANY_CHAR) {
				
				functionReturnValue = true;

			} else if (sMaskChar == ANY_ALPHA) {
				
				functionReturnValue = (Strings.InStr(1, ALPHA_CHARS, Strings.UCase(sBarcodeChar)) != 0);

			} else if (sMaskChar == ANY_NUMERIC) {
				
				functionReturnValue = (Strings.InStr(1, NUMBERS, sBarcodeChar) != 0);

			} else {
				
				functionReturnValue = (sBarcodeChar == sMaskChar);
			}
			return functionReturnValue;

		}
	}
}
