using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
 
namespace DS7Cart
{
	static class TechmotiveSecurity
	{

//Application-specific Security Bits Available in Techmotive Security
//
		public const int SECURITY_APPLICATION_BIT1 = 0x10;
        public const int SECURITY_APPLICATION_BIT2 = 0x20;
        public const int SECURITY_APPLICATION_BIT3 = 0x40;
        public const int SECURITY_APPLICATION_BIT4 = 0x80;
        public const int SECURITY_APPLICATION_BIT5 = 0x1000;
        public const int SECURITY_APPLICATION_BIT6 = 0x2000;
        public const int SECURITY_APPLICATION_BIT7 = 0x4000;
        public const int SECURITY_APPLICATION_BIT8 = 0x8000;

		public enum Retcodes
		{
			VU_SUCCESS = 0,
			VU_USERMGT_MISSING = 1,
			VU_BADFILE = 2,
			VU_INVALID_USERNAME = 3,
			VU_INVALID_PASSWORD = 4
		}


    }
}
