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
	static class modCommunicationStatus
	{

        public static int pintBackgroundCommunications = 0;
        public static int pintOPSequenceSelected = 0;

        public static bool pboolOPToolEnabled;
        public static bool pboolOPFasteningDataSubscribed;
        public static int pintOPActivePort = 0; // it is assumed just one port for now. Port is a relative port number for OP communication. 
        public static int pintOPSubscriberSequentialNumber = 0; // sequential number of current connection. 

    }
}
