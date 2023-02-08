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
	internal partial class fAdo : System.Windows.Forms.Form
	{
//
// fAdo: Form to contain Ado Data Controls used by Build form (frmRunSeq)
//
// This form exists only to provide a way to close the connections
// between the Ado data controls used by frmRunSeq and the database files.
// After much trial and error, we determined that unloading the containing
// form is the only way to close these connections.  Since we do not
// want to unload frmRunSeq, we moved to Ado data controls to a separate form.
//
//
	}
}
