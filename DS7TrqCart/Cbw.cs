using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace MFS_II_Cart
{
    public class Cbw
    {
        //*********************************************************************
        //
        //  File: CBW.BAS
        //
        //  (c) Copyright 1996 - 2001 by Measurement Computing
        //      All Rights Reserved
        //
        // This file contains the Visual BASIC declarations for all Measurement
        // Computing library commands.   This file should be included in the
        // project as a Global Module
        //
        //***********************************************************************

        // Current Revision Number
        public const double CURRENTREVNUM = 5.21;
        // Error Codes
        public const short NOERRORS = 0;
        public const short BADBOARD = 1;
        public const short DEADDIGITALDEV = 2;
        public const short DEADCOUNTERDEV = 3;
        public const short DEADDADEV = 4;
        public const short DEADADDEV = 5;
        public const short NOTDIGITALCONF = 6;
        public const short NOTCOUNTERCONF = 7;
        public const short NOTDACONF = 8;
        public const short NOTADCONF = 9;
        public const short NOTMUXCONF = 10;
        public const short BADPORTNUM = 11;
        public const short BADCOUNTERDEVNUM = 12;
        public const short BADDADEVNUM = 13;
        public const short BADSAMPLEMODE = 14;
        public const short BADINT = 15;
        public const short BADADCHAN = 16;
        public const short BADCOUNT = 17;
        public const short BADCNTRCONFIG = 18;
        public const short BADDAVAL = 19;
        public const short BADDACHAN = 20;
        public const short ALREADYACTIVE = 22;
        public const short PAGEOVERRUN = 23;
        public const short BADRATE = 24;
        public const short COMPATMODE = 25;
        public const short TRIGSTATE = 26;
        public const short ADSTATUSHUNG = 27;
        public const short TOOFEW = 28;
        public const short OVERRUN = 29;
        public const short BADRANGE = 30;
        public const short NOPROGGAIN = 31;
        public const short BADFILENAME = 32;
        public const short DISKISFULL = 33;
        public const short COMPATWARN = 34;
        public const short BADPOINTER = 35;
        public const short TOOMANYGAINS = 36;
        public const short RATEWARNING = 37;
        public const short CONVERTDMA = 38;
        public const short DTCONNECTERR = 39;
        public const short FORECONTINUOUS = 40;
        public const short BADBOARDTYPE = 41;
        public const short WRONGDIGCONFIG = 42;
        public const short NOTCONFIGURABLE = 43;
        public const short BADPORTCONFIG = 44;
        public const short BADFIRSTPOINT = 45;
        public const short ENDOFFILE = 46;
        public const short NOT8254CTR = 47;
        public const short NOT9513CTR = 48;
        public const short BADTRIGTYPE = 49;
        public const short BADTRIGVALUE = 50;
        public const short BADOPTION = 52;
        public const short BADPRETRIGCOUNT = 53;
        public const short BADDIVIDER = 55;
        public const short BADSOURCE = 56;
        public const short BADCOMPARE = 57;
        public const short BADTIMEOFDAY = 58;
        public const short BADGATEINTERVAL = 59;
        public const short BADGATECNTRL = 60;
        public const short BADCOUNTEREDGE = 61;
        public const short BADSPCLGATE = 62;
        public const short BADRELOAD = 63;
        public const short BADRECYCLEFLAG = 64;
        public const short BADBCDFLAG = 65;
        public const short BADDIRECTION = 66;
        public const short BADOUTCONTROL = 67;
        public const short BADBITNUMBER = 68;
        public const short NONEENABLED = 69;
        public const short BADCTRCONTROL = 70;
        public const short BADEXPCHAN = 71;
        public const short WRONGADRANGE = 72;
        public const short OUTOFRANGE = 73;
        public const short BADTEMPSCALE = 74;
        public const short BADERRCODE = 75;
        public const short NOQUEUE = 76;
        public const short CONTINUOUSCOUNT = 77;
        public const short UNDERRUN = 78;
        public const short BADMEMMODE = 79;
        public const short FREQOVERRUN = 80;
        public const short NOCJCCHAN = 81;
        public const short BADCHIPNUM = 82;
        public const short DIGNOTENABLED = 83;
        public const short CONVERT16BITS = 84;
        public const short NOMEMBOARD = 85;
        public const short DTACTIVE = 86;
        public const short NOTMEMCONF = 87;
        public const short ODDCHAN = 88;
        public const short CTRNOINIT = 89;
        public const short NOT8536CTR = 90;
        public const short FREERUNNING = 91;
        public const short INTERRUPTED = 92;
        public const short NOSELECTORS = 93;
        public const short NOBURSTMODE = 94;
        public const short NOTWINDOWSFUNC = 95;
        public const short NOTSIMULCONF = 96;
        public const short EVENODDMISMATCH = 97;
        public const short M1RATEWARNING = 98;
        public const short NOTRS485 = 99;
        public const short NOTDOSFUNC = 100;
        public const short RANGEMISMATCH = 101;
        public const short CLOCKTOOSLOW = 102;
        public const short BADCALFACTORS = 103;
        public const short BADCONFIGTYPE = 104;
        public const short BADCONFIGITEM = 105;
        public const short NOPCMCIABOARD = 106;
        public const short NOBACKGROUND = 107;
        public const short STRINGTOOSHORT = 108;
        public const short CONVERTEXTMEM = 109;
        public const short BADEUADD = 110;
        public const short DAS16JRRATEWARNING = 111;
        public const short DAS08TOOLOWRATE = 112;
        // more than one sensor type defined for EXP-GP
        public const short AMBIGSENSORTYPE = 114;
        // no sensor type defined for EXP-GP
        public const short NOSENSORTYPEONGP = 115;
        // 12 bit board without chan tags - converted in ISR
        public const short NOCONVERSIONNEEDED = 116;
        public const short NOEXTCONTINUOUS = 117;
        // cbConvertPretirg called after cbPretrigScan failed
        public const short INVALIDPRETRIGCONVERT = 118;
        // Bad arg to CLoad for 9513 }
        public const short BADCTRREG = 119;
        // Invalid trigger threshold specified in cbSetTrigger }
        public const short BADTRIGTHRESHOLD = 120;
        // Bad PCM Card slot reference
        public const short BADPCMSLOTREF = 121;
        // Ambiguous PCM Card slot reference
        public const short AMBIGPCMSLOTREF = 122;
        // Bad sensor type selected in Instacal
        public const short BADSENSORTYPE = 123;
        // tried to delete board number which doesn't exist
        public const short DELBOARDNOTEXIST = 124;
        // board name file not found
        public const short NOBOARDNAMEFILE = 125;
        // configuration file not found
        public const short CFGFILENOTFOUND = 126;
        // CBUL.386 device driver not installed
        public const short NOVDDINSTALLED = 127;
        // No Windows memory available
        public const short NOWINDOWSMEMORY = 128;
        // No DOS memory available
        public const short OUTOFDOSMEMORY = 129;
        // Option on longer supporeted in cbGetConfig/cbSetConfig
        public const short OBSOLETEOPTION = 130;
        // No registry entry for this PCMCIA board
        public const short NOPCMREGKEY = 131;
        // CBUL32.SYS device driver not installed
        public const short NOCBUL32SYS = 132;
        // No memory for device driver's DMA buffer
        public const short NODMAMEMEMORY = 133;
        // IRQ in use by another device
        public const short IRQNOTAVAILABLE = 134;
        // This board does not have an LS7266 counter /
        public const short NOT7266CTR = 135;
        // Invalid quadrature specified
        public const short BADQUADRATURE = 136;
        // Invalid counting mode specified
        public const short BADCOUNTMODE = 137;
        // Invalid data encoding specified
        public const short BADENCODING = 138;
        // Invalid index mode specified
        public const short BADINDEXMODE = 139;
        // Invalid invert index specified
        public const short BADINVERTINDEX = 140;
        // Invalid flag pins specified
        public const short BADFLAGPINS = 141;
        // This board does not support cbCStatus()
        public const short NOCTRSTATUS = 142;
        // Gating and indexing not allowed simultaneously
        public const short NOGATEALLOWED = 143;
        // Indexing not allowed in non-quadratue mode
        public const short NOINDEXALLOWED = 144;
        // Temperature input has open connection
        public const short OPENCONNECTION = 145;
        // Count must be integer multiple of packetsize for recycle mode.
        public const short BMCONTINUOUSCOUNT = 146;
        // Invalid pointer to callback function passed as arg
        public const short BADCALLBACKFUNC = 147;
        // Metrabus in use
        public const short MBUSINUSE = 148;
        // MetraBus I/O card has no configured controller card
        public const short MBUSNOCTLR = 149;
        // Invalid event type specified for this board.
        public const short BADEVENTTYPE = 150;
        // An event handler has already been enabled for this event type
        public const short ALREADYENABLED = 151;
        // Invalid event count specified.
        public const short BADEVENTSIZE = 152;
        // Unable to install event handler
        public const short CANTINSTALLEVENT = 153;
        // Buffer is too small for operation
        public const short BADBUFFERSIZE = 154;
        // Invalid Analog Input Mode (RSE, NRSE, DIFF)
        public const short BADAIMODE = 155;

        // 200-299 = 16 bit library internal errors
        public const short INTERNALERR = 200;
        // DMA buffer could not be locked
        public const short CANT_LOCK_DMA_BUF = 201;
        // DMA already controlled by another device
        public const short DMA_IN_USE = 202;
        // Invalid Windows memory handle
        public const short BAD_MEM_HANDLE = 203;

        // 300-399 = 32 bit library internal errors
        public const short INTERNALERR32 = 300;
        // Error reading from configuration file
        public const short CFG_FILE_READ_FAILURE = 304;
        // Error writing to configuration file
        public const short CFG_FILE_WRITE_FAILURE = 305;
        // Cannot open configuration file
        public const short CFGFILE_CANT_OPEN = 308;
        // Overflow of RTD conversion
        public const short BAD_RTD_CONVERSION = 325;
        // PCI BIOS not present on the PC
        public const short NO_PCI_BIOS = 326;
        // Specified PCI board not detected
        public const short BAD_PCI_INDEX = 327;
        // Specified PCI board not detected
        public const short NO_PCI_BOARD = 328;
        // Cannot install interrupt handler. IRQ already in use
        public const short CANT_INSTALL_INT = 334;

        // 400-499 = PCMCIA errors
        public const short PCMCIAERRS = 400;

        // These are the most commonly occurring remapped DOS error codes
        public const short DOSBADFUNC = 501;
        public const short DOSFILENOTFOUND = 502;
        public const short DOSPATHNOTFOUND = 503;
        public const short DOSNOHANDLES = 504;
        public const short DOSACCESSDENIED = 505;
        public const short DOSINVALIDHANDLE = 506;
        public const short DOSNOMEMORY = 507;
        public const short DOSBADDRIVE = 515;
        public const short DOSTOOMANYFILES = 518;
        public const short DOSWRITEPROTECT = 519;
        public const short DOSDRIVENOTREADY = 521;
        public const short DOSSEEKERROR = 525;
        public const short DOSWRITEFAULT = 529;
        public const short DOSREADFAULT = 530;
        public const short DOSGENERALFAULT = 531;

        // Cannot enable interrupt. IRQ already in use
        public const short WIN_CANNOT_ENABLE_INT = 603;
        // Cannot disable interrupts
        public const short WIN_CANNOT_DISABLE_INT = 605;
        // Insufficient memory to page lock data buffer
        public const short WIN_CANT_PAGE_LOCK_BUFFER = 606;
        // PCM card not detected
        public const short NO_PCM_CARD = 630;


        // Types of operations or functions
        // Analog Input Function
        public const short AIFUNCTION = 1;
        // Analog Output Function
        public const short AOFUNCTION = 2;
        // Digital Input Function
        public const short DIFUNCTION = 3;
        // Digital Output Function
        public const short DOFUNCTION = 4;
        // Counter Function
        public const short CTRFUNCTION = 5;


        public const short NotUsed = -1;

        // Maximum length of error string
        public const short ERRSTRLEN = 80;

        // Maximum length of board name string
        public const short BOARDNAMELEN = 25;


        // Status values
        public const short IDLE = 0;
        public const short RUNNING = 1;


        public const short CBENABLED = 1;
        public const short CBDISABLED = 0;


        // Types of error reporting
        public const short DONTPRINT = 0;
        public const short PRINTWARNINGS = 1;
        public const short PRINTFATAL = 2;
        public const short PRINTALL = 3;

        // Types of error handling
        public const short DONTSTOP = 0;
        public const short STOPFATAL = 1;
        public const short STOPALL = 2;

        // Types of digital input ports
        public const short DIGITALOUT = 1;
        public const short DIGITALIN = 2;

        // DT Modes for cbSetDTMode ()
        public const short DTIN = 0;
        public const short DTOUT = 2;

        public const short FROMHERE = -1;
        public const short GETFIRST = -2;
        public const short GETNEXT = -3;

        //  Temperature scales
        public const short CELSIUS = 0;
        public const short FAHRENHEIT = 1;
        public const short KELVIN = 2;
        public const short VOLTS = 4;

        // Types of digital I/O Ports
        public const short AUXPORT = 1;
        public const short FIRSTPORTA = 10;
        public const short FIRSTPORTB = 11;
        public const short FIRSTPORTCL = 12;
        public const short FIRSTPORTCH = 13;
        public const short SECONDPORTA = 14;
        public const short SECONDPORTB = 15;
        public const short SECONDPORTCL = 16;
        public const short SECONDPORTCH = 17;
        public const short THIRDPORTA = 18;
        public const short THIRDPORTB = 19;
        public const short THIRDPORTCL = 20;
        public const short THIRDPORTCH = 21;
        public const short FOURTHPORTA = 22;
        public const short FOURTHPORTB = 23;
        public const short FOURTHPORTCL = 24;
        public const short FOURTHPORTCH = 25;
        public const short FIFTHPORTA = 26;
        public const short FIFTHPORTB = 27;
        public const short FIFTHPORTCL = 28;
        public const short FIFTHPORTCH = 29;
        public const short SIXTHPORTA = 30;
        public const short SIXTHPORTB = 31;
        public const short SIXTHPORTCL = 32;
        public const short SIXTHPORTCH = 33;
        public const short SEVENTHPORTA = 34;
        public const short SEVENTHPORTB = 35;
        public const short SEVENTHPORTCL = 36;
        public const short SEVENTHPORTCH = 37;
        public const short EIGHTHPORTA = 38;
        public const short EIGHTHPORTB = 39;
        public const short EIGHTHPORTCL = 40;
        public const short EIGHTHPORTCH = 41;


        // Selectable A/D Ranges codes
        // Bipolar Ranges (-10 to +10 Volts)
        public const short BIP10VOLTS = 1;
        public const short BIP5VOLTS = 0;
        public const short BIP2PT5VOLTS = 2;
        public const short BIP2VOLTS = 14;
        public const short BIP1PT25VOLTS = 3;
        public const short BIP1VOLTS = 4;
        public const short BIPPT625VOLTS = 5;
        public const short BIPPT5VOLTS = 6;
        public const short BIPPT25VOLTS = 12;
        public const short BIPPT2VOLTS = 13;
        public const short BIPPT1VOLTS = 7;
        public const short BIPPT05VOLTS = 8;
        public const short BIPPT01VOLTS = 9;
        public const short BIPPT005VOLTS = 10;
        public const short BIP1PT67VOLTS = 11;

        // Unipolar Ranges (0 to 10 Volts)
        public const short UNI10VOLTS = 100;
        public const short UNI5VOLTS = 101;
        public const short UNI2PT5VOLTS = 102;
        public const short UNI2VOLTS = 103;
        public const short UNI1PT25VOLTS = 104;
        public const short UNI1VOLTS = 105;
        public const short UNIPT5VOLTS = 110;
        public const short UNIPT25VOLTS = 111;
        public const short UNIPT2VOLTS = 112;
        public const short UNIPT1VOLTS = 106;
        public const short UNIPT01VOLTS = 107;
        public const short UNIPT02VOLTS = 108;
        public const short UNI1PT67VOLTS = 109;

        // Current Ranges (4 to 20 ma )
        public const short MA4TO20 = 200;
        public const short MA2to10 = 201;
        public const short MA1TO5 = 202;
        public const short MAPT5TO2PT5 = 203;

        // Unipolar range
        public const short UNIPOLAR = 300;
        // Bipolar range
        public const short BIPOLAR = 301;

        // Types of D/A
        public const short ADDA1 = 0;
        public const short ADDA2 = 1;

        // 8536 counter output 1 control
        public const short NOTLINKED = 0;
        public const short GATECTR2 = 1;
        public const short TRIGCTR2 = 2;
        public const short INCTR2 = 3;

        // Types of 8254 Counter configurations
        public const short HIGHONLASTCOUNT = 0;
        public const short ONESHOT = 1;
        public const short RATEGENERATOR = 2;
        public const short SQUAREWAVE = 3;
        public const short SOFTWARESTROBE = 4;
        public const short HARDWARESTROBE = 5;

        // Where to reload from for 9513 counters
        public const short LOADREG = 0;
        public const short LOADANDHOLDREG = 1;

        // Counter recycle modes
        public const short ONETIME = 0;
        public const short RECYCLE = 1;

        // Direction of counting for 9513 counters
        public const short COUNTDOWN = 0;
        public const short COUNTUP = 1;

        // Types of count detection for 9513 counters
        public const short POSITIVEEDGE = 0;
        public const short NEGATIVEEDGE = 1;

        // Counter output control
        public const short ALWAYSLOW = 0;
        public const short HIGHPULSEONTC = 1;
        public const short TOGGLEONTC = 2;
        public const short DISCONNECTED = 4;
        public const short LOWPULSEONTC = 5;
        public const short HIGHUNTILTC = 6;

        // Counter input sources
        public const short TCPREVCTR = 0;
        public const short CTRINPUT1 = 1;
        public const short CTRINPUT2 = 2;
        public const short CTRINPUT3 = 3;
        public const short CTRINPUT4 = 4;
        public const short CTRINPUT5 = 5;
        public const short GATE1 = 6;
        public const short GATE2 = 7;
        public const short GATE3 = 8;
        public const short GATE4 = 9;
        public const short GATE5 = 10;
        public const short FREQ1 = 11;
        public const short FREQ2 = 12;
        public const short FREQ3 = 13;
        public const short FREQ4 = 14;
        public const short FREQ5 = 15;
        public const short CTRINPUT6 = 101;
        public const short CTRINPUT7 = 102;
        public const short CTRINPUT8 = 103;
        public const short CTRINPUT9 = 104;
        public const short CTRINPUT10 = 105;
        public const short GATE6 = 106;
        public const short GATE7 = 107;
        public const short GATE8 = 108;
        public const short GATE9 = 109;
        public const short GATE10 = 110;
        public const short FREQ6 = 111;
        public const short FREQ7 = 112;
        public const short FREQ8 = 113;
        public const short FREQ9 = 114;
        public const short FREQ10 = 115;

        public const short CTRINPUT11 = 201;
        public const short CTRINPUT12 = 202;
        public const short CTRINPUT13 = 203;
        public const short CTRINPUT14 = 204;
        public const short CTRINPUT15 = 205;
        public const short GATE11 = 206;
        public const short GATE12 = 207;
        public const short GATE13 = 208;
        public const short GATE14 = 209;
        public const short GATE15 = 210;
        public const short FREQ11 = 211;
        public const short FREQ12 = 212;
        public const short FREQ13 = 213;
        public const short FREQ14 = 214;
        public const short FREQ15 = 215;
        public const short CTRINPUT16 = 301;
        public const short CTRINPUT17 = 302;
        public const short CTRINPUT18 = 303;
        public const short CTRINPUT19 = 304;
        public const short CTRINPUT20 = 305;
        public const short GATE16 = 306;
        public const short GATE17 = 307;
        public const short GATE18 = 308;
        public const short GATE19 = 309;
        public const short GATE20 = 310;
        public const short FREQ16 = 311;
        public const short FREQ17 = 312;
        public const short FREQ18 = 313;
        public const short FREQ19 = 314;
        public const short FREQ20 = 315;

        // 9513 Counter registers
        public const short LOADREG1 = 1;
        public const short LOADREG2 = 2;
        public const short LOADREG3 = 3;
        public const short LOADREG4 = 4;
        public const short LOADREG5 = 5;
        public const short LOADREG6 = 6;
        public const short LOADREG7 = 7;
        public const short LOADREG8 = 8;
        public const short LOADREG9 = 9;
        public const short LOADREG10 = 10;

        public const short LOADREG11 = 11;
        public const short LOADREG12 = 12;
        public const short LOADREG13 = 13;
        public const short LOADREG14 = 14;
        public const short LOADREG15 = 15;
        public const short LOADREG16 = 16;
        public const short LOADREG17 = 17;
        public const short LOADREG18 = 18;
        public const short LOADREG19 = 19;
        public const short LOADREG20 = 20;

        public const short HOLDREG1 = 101;
        public const short HOLDREG2 = 102;
        public const short HOLDREG3 = 103;
        public const short HOLDREG4 = 104;
        public const short HOLDREG5 = 105;
        public const short HOLDREG6 = 106;
        public const short HOLDREG7 = 107;
        public const short HOLDREG8 = 108;
        public const short HOLDREG9 = 109;
        public const short HOLDREG10 = 110;

        public const short HOLDREG11 = 111;
        public const short HOLDREG12 = 112;
        public const short HOLDREG13 = 113;
        public const short HOLDREG14 = 114;
        public const short HOLDREG15 = 115;
        public const short HOLDREG16 = 116;
        public const short HOLDREG17 = 117;
        public const short HOLDREG18 = 118;
        public const short HOLDREG19 = 119;
        public const short HOLDREG20 = 120;

        public const short ALARM1CHIP1 = 201;
        public const short ALARM2CHIP1 = 202;
        public const short ALARM1CHIP2 = 301;
        public const short ALARM2CHIP2 = 302;
        public const short ALARM1CHIP3 = 401;
        public const short ALARM2CHIP3 = 402;
        public const short ALARM1CHIP4 = 501;
        public const short ALARM2CHIP4 = 502;

        // LS7266 Counter registers
        public const short COUNT1 = 601;
        public const short COUNT2 = 602;
        public const short COUNT3 = 603;
        public const short COUNT4 = 604;

        public const short PRESET1 = 701;
        public const short PRESET2 = 702;
        public const short PRESET3 = 703;
        public const short PRESET4 = 704;

        public const short PRESCALER1 = 801;
        public const short PRESCALER2 = 802;
        public const short PRESCALER3 = 803;
        public const short PRESCALER4 = 804;


        //  Counter Gate Control
        public const short NOGATE = 0;
        public const short AHLTCPREVCTR = 1;
        public const short AHLNEXTGATE = 2;
        public const short AHLPREVGATE = 3;
        public const short AHLGATE = 4;
        public const short ALLGATE = 5;
        public const short AHEGATE = 6;
        public const short ALEGATE = 7;

        // 7266 Counter Quadrature values
        public const short NO_QUAD = 0;
        public const short X1_QUAD = 1;
        public const short X2_QUAD = 2;
        public const short X4_QUAD = 4;

        // 7266 Counter Counting Modes
        public const short NORMAL_MODE = 0;
        public const short RANGE_LIMIT = 1;
        public const short NO_RECYCLE = 2;
        public const short MODULO_N = 3;

        // 7266 Counter encodings
        public const short BCD_ENCODING = 1;
        public const short BINARY_ENCODING = 2;

        // 7266 Counter Index Modes
        public const short INDEX_DISABLED = 0;
        public const short LOAD_CTR = 1;
        public const short LOAD_OUT_LATCH = 2;
        public const short RESET_CTR = 3;

        // 7266 Counter Flag Pins
        public const short CARRY_BORROW = 1;
        public const short COMPARE_BORROW = 2;
        public const short CARRYBORROW_UPDOWN = 3;
        public const short INDEX_ERROR = 4;

        // Counter status bits
        public const short C_UNDERFLOW = 0x1;
        public const short C_OVERFLOW = 0x2;
        public const short C_COMPARE = 0x4;
        public const short C_SIGN = 0x8;
        public const short C_ERROR = 0x10;
        public const short C_UP_DOWN = 0x20;
        public const short C_INDEX = 0x40;


        // Types of triggers
        public const short TRIGABOVE = 0;
        public const short TRIGBELOW = 1;
        public const int GATENEGHYS = (TRIGBELOW + 1);
        public const int GATEPOSHYS = (TRIGBELOW + 2);
        public const int GATEABOVE = (TRIGBELOW + 3);
        public const int GATEBELOW = (TRIGBELOW + 4);
        public const int GATEINWINDOW = (TRIGBELOW + 5);
        public const int GATEOUTWINDOW = (TRIGBELOW + 6);
        public const int GATEHIGH = (TRIGBELOW + 7);
        public const int GATELOW = (TRIGBELOW + 8);
        public const int TRIGHIGH = (TRIGBELOW + 9);
        public const int TRIGLOW = (TRIGBELOW + 10);
        public const int TRIGPOSEDGE = (TRIGBELOW + 11);
        public const int TRIGNEGEDGE = (TRIGBELOW + 12);


        // Types of configuration information
        public const short GLOBALINFO = 1;
        public const short BOARDINFO = 2;
        public const short DIGITALINFO = 3;
        public const short COUNTERINFO = 4;
        public const short EXPANSIONINFO = 5;
        public const short MISCINFO = 6;
        public const short EXPINFOARRAY = 7;
        public const short MEMINFO = 8;

        // Types of global configuration information
        // Config file format version number
        public const short GIVERSION = 36;
        // Maximum number of boards
        public const short GINUMBOARDS = 38;
        // Maximum number of expansion boards
        public const short GINUMEXPBOARDS = 40;

        // Types of board configuration information
        // Base Address
        public const short BIBASEADR = 0;
        // Board Type (0x101 - 0x7FFF)
        public const short BIBOARDTYPE = 1;
        // Interrupt level
        public const short BIINTLEVEL = 2;
        // DMA channel
        public const short BIDMACHAN = 3;
        // TRUE or FALSE
        public const short BIINITIALIZED = 4;
        // Clock freq (1, 10 or bus)
        public const short BICLOCK = 5;
        // Switch selectable range
        public const short BIRANGE = 6;
        // Number of A/D channels
        public const short BINUMADCHANS = 7;
        // Supports expansion boards TRUE/FALSE
        public const short BIUSESEXPS = 8;
        // Number of digital devices
        public const short BIDINUMDEVS = 9;
        // Index into digital information
        public const short BIDIDEVNUM = 10;
        // Number of counter devices
        public const short BICINUMDEVS = 11;
        // Index into counter information
        public const short BICIDEVNUM = 12;
        // Number of D/A channels
        public const short BINUMDACHANS = 13;
        // Wait state enabled TRUE/FALSE
        public const short BIWAITSTATE = 14;
        // I/O address space used by board
        public const short BINUMIOPORTS = 15;
        // Board number of parent board
        public const short BIPARENTBOARD = 16;
        // Board number of connected DT board
        public const short BIDTBOARD = 17;

        // Types of digital device information
        // Base address
        public const short DIBASEADR = 0;
        // TRUE or FALSE
        public const short DIINITIALIZED = 1;
        // AUXPORT or xPORTA - CH
        public const short DIDEVTYPE = 2;
        // Bit mask for this port
        public const short DIMASK = 3;
        // Read required before write
        public const short DIREADWRITE = 4;
        // Current configuration
        public const short DICONFIG = 5;
        // Number of bits in port
        public const short DINUMBITS = 6;
        // Current value of outputs
        public const short DICURVAL = 7;

        // Types of counter device information
        // Base address
        public const short CIBASEADR = 0;
        // TRUE or FALSE
        public const short CIINITIALIZED = 1;
        // Counter type 8254, 9513 or 8536
        public const short CICTRTYPE = 2;
        // Which counter on chip
        public const short CICTRNUM = 3;
        // Configuration byte
        public const short CICONFIGBYTE = 4;

        // Types of expansion board information
        // Expansion board type
        public const short XIBOARDTYPE = 0;
        // 0 - 15
        public const short XIMUXADCHAN1 = 1;
        // 0 - 15 or NOTUSED
        public const short XIMUXADCHAN2 = 2;
        // Range (gain) of low 16 chans
        public const short XIRANGE1 = 3;
        // Range (gain) of high 16 chans
        public const short XIRANGE2 = 4;
        // 0 - 15 or NOTUSED
        public const short XICJCCHAN = 5;
        // TYPEJ, TYPEK, TYPEB, TYPET, TYPEE, TYPER, or TYPES
        public const short XITHERMTYPE = 6;
        // Number of expansion channels on board
        public const short XINUMEXPCHANS = 7;
        // Board number of parent A/D board
        public const short XIPARENTBOARD = 8;
        // 16 words of misc options
        public const short XISPARE0 = 9;

        // Types of Events
        public const int ON_SCAN_ERROR = 0x1;
        public const int ON_EXTERNAL_INTERRUPT = 0x2;
        public const int ON_PRETRIGGER = 0x4;
        public const int ON_DATA_AVAILABLE = 0x8;
        public const int ON_END_OF_AI_SCAN = 0x10;
        public const int ON_END_OF_AO_SCAN = 0x20;
        public const int ALL_EVENT_TYPES = 0xff;


        //#if Win32
            
            public const int FOREGROUND = 0x0;
            public const int BACKGROUND = 0x1;

            public const int SINGLEEXEC = 0x0;
            public const int CONTINUOUS = 0x2;

            public const int TIMED = 0x0;
            public const int EXTCLOCK = 0x4;

            public const int NOCONVERTDATA = 0x0;
            public const int CONVERTDATA = 0x8;

            public const int NODTCONNECT = 0x0;
            public const int DTCONNECT = 0x10;

            public const int DEFAULTIO = 0x0;
            public const int SINGLEIO = 0x20;
            public const int DMAIO = 0x40;
            public const int BLOCKIO = 0x60;

            public const int BYTEXFER = 0x0;
            public const int WORDXFER = 0x100;

            public const int INDIVIDUAL = 0x0;
            public const int SIMULTANEOUS = 0x200;

            
            public const int FILTER_Renamed = 0x0;
            public const int NOFILTER = 0x400;

            public const int NORMMEMORY = 0x0;
            public const int EXTMEMORY = 0x800;

            public const int BURSTMODE = 0x1000;

            public const int NOTODINTS = 0x2000;

            public const int EXTTRIGGER = 0x4000;

            public const int NOCALIBRATEDATA = 0x8000;
            public const int CALIBRATEDATA = 0x0;

            	// 32-bit function prototypes
            
            [DllImport("cbw32.dll")]
            static extern int cbLoadConfig(string CfgFileName);
            
            [DllImport("cbw32.dll")]
    static extern int cbSaveConfig(string CfgFileName);
    
    [DllImport("cbw32.dll")]
    static extern int cbAConvertData(int BoardNum, int NumPoints, ref short ADData, ref short ChanTags);
    
    [DllImport("cbw32.dll")]
    static extern int cbACalibrateData(int BoardNum, int NumPoints, int Gain, ref short ADData);
    
    [DllImport("cbw32.dll")]
    static extern int cbAConvertPretrigData(int BoardNum, int PretrigCount, int TotalCount, ref short ADData, ref short ChanTags);
    
    [DllImport("cbw32.dll")]
    static extern int cbAIn(int BoardNum, int Chan, int Gain, ref short DataValue);
    
    [DllImport("cbw32.dll")]
    static extern int cbAInScan(int BoardNum, int LowChan, int HighChan, int CBCount, ref int CBRate, int Gain, int MemHandle, int Options);
    
    [DllImport("cbw32.dll")]
    static extern int cbALoadQueue(int BoardNum, ref short ChanArray, ref short GainArray, int NumChans);
    
    [DllImport("cbw32.dll")]
    static extern int cbAOut(int BoardNum, int Chan, int Gain, short DataValue);
    
    [DllImport("cbw32.dll")]
    static extern int cbAOutScan(int BoardNum, int LowChan, int HighChan, int CBCount, ref int CBRate, int Gain, int MemHandle, int Options);
    
    [DllImport("cbw32.dll")]
    static extern int cbAPretrig(int BoardNum, int LowChan, int HighChan, ref int PretrigCount, ref int CBCount, ref int CBRate, int Gain, int MemHandle, int Options);
    
    [DllImport("cbw32.dll")]
    static extern int cbATrig(int BoardNum, int Chan, int TrigType, short TrigValue, int Gain, ref short DataValue);
    
    [DllImport("cbw32.dll")]
    static extern int cbC7266Config(int BoardNum, int CounterNum, int Quadrature, int CountingMode, int DataEncoding, int IndexMode, int InvertIndex, int FlagPins, int GateEnable);
    
    [DllImport("cbw32.dll")]
    static extern int cbC8254Config(int BoardNum, int CounterNum, int Config);
    
    [DllImport("cbw32.dll")]
    static extern int cbC8536Config(int BoardNum, int CounterNum, int OutputControl, int RecycleMode, int Retrigger);
    
    [DllImport("cbw32.dll")]
    static extern int cbC9513Config(int BoardNum, int CounterNum, int GateControl, int CounterEdge, int CountSource, int SpecialGate, int Reload, int RecycleMode, int BCDMode, int CountDirec, int OutputCtrl);
    
    [DllImport("cbw32.dll")]
    static extern int cbC8536Init(int BoardNum, int ChipNum, int Ctr1Output);
    
    
    [DllImport("cbw32.dll")]
    static extern int cbC9513Init(int BoardNum, int ChipNum, int FOutDivider, int FOutSource, int Compare1, int Compare2, int TimeOfDay_Renamed);
    
    [DllImport("cbw32.dll")]
    static extern int cbCStoreOnInt(int BoardNum, int IntCount, ref short CntrControl, int DataBuffer);
    
    [DllImport("cbw32.dll")]
    static extern int cbCFreqIn(int BoardNum, int SigSource, int GateInterval, ref short CBCount, ref int Freq);


    // *****************************************************************************
    //    Legacy Function Prototypes: to revert to legacy calls, un-comment the
    //           prototypes immediately below.
    // 
    //       Declare Function cbCIn Lib "cbw32.dll" (ByVal BoardNum&, ByVal CounterNum&, CBCount&) As Long
    // 
    //    Remove the following if using the above legacy function prototypes.
    [DllImport("cbw32.dll")]
    static extern int cbCIn(int BoardNum, int CounterNum, ref short CBCount);
    
    // *****************************************************************************
    [DllImport("cbw32.dll")]
    static extern int cbCIn32(int BoardNum, int CounterNum, ref int CBCount);
    
    [DllImport("cbw32.dll")]
    static extern int cbCLoad(int BoardNum, int RegNum, int LoadValue);
    
    [DllImport("cbw32.dll")]
    static extern int cbCLoad32(int BoardNum, int RegNum, int LoadValue);
    
    [DllImport("cbw32.dll")]
    static extern int cbCStatus(int BoardNum, int CounterNum, ref int StatusBits);
    
    [DllImport("cbw32.dll")]
   public static extern int cbDBitIn(int BoardNum, int PortType, int BitNum, ref short BitValue);
    
    [DllImport("cbw32.dll")]
   public static extern int cbDBitOut(int BoardNum, int PortType, int BitNum, int BitValue);
    
    [DllImport("cbw32.dll")]
   public static extern int cbDConfigPort(int BoardNum, int PortNum, int Direction);
    
    [DllImport("cbw32.dll")]
    static extern int cbDConfigBit(int BoardNum, int PortNum, int BitNum, int Direction);
    
    [DllImport("cbw32.dll")]
   public static extern int cbDeclareRevision(ref float RevNum);
    
    [DllImport("cbw32.dll")]
    static extern int cbDIn(int BoardNum, int PortNum, ref short DataValue);
    
    [DllImport("cbw32.dll")]
    static extern int cbDInScan(int BoardNum, int PortNum, int CBCount, ref int CBRate, int MemHandle, int Options);
    
    [DllImport("cbw32.dll")]
   public static extern int cbDOut(int BoardNum, int PortNum, short DataValue);
    
    [DllImport("cbw32.dll")]
    static extern int cbDOutScan(int BoardNum, int PortNum, int CBCount, ref int CBRate, int MemHandle, int Options);
    
    [DllImport("cbw32.dll")]
   public static extern int cbErrHandling(int ErrReporting, int ErrHandling);
    
    [DllImport("cbw32.dll")]
    static extern int cbFileAInScan(int BoardNum, int LowChan, int HighChan, int CBCount, ref int CBRate, int Gain, string FileName, int Options);
    
    [DllImport("cbw32.dll")]
    static extern int cbFileGetInfo(string FileName, ref short LowChan, ref short HighChan, ref int PretrigCount, ref int TotalCount, ref int CBRate, ref int Gain);
    
    [DllImport("cbw32.dll")]
    static extern int cbFilePretrig(int BoardNum, int LowChan, int HighChan, ref int PretrigCount, ref int CBCount, ref int CBRate, int Gain, string FileName, int Options);
    
    [DllImport("cbw32.dll")]
    static extern int cbFileRead(string FileName, int FirstPoint, ref int NumPoints, ref short DataBuffer);
    
    [DllImport("cbw32.dll")]
    static extern int cbGetErrMsg(int ErrCode, string ErrMsg);
    
    [DllImport("cbw32.dll")]
    static extern int cbGetRevision(ref float DLLRevNum, ref float VXDRevNum);
    
    // *****************************************************************************
    //    Legacy Function Prototypes: to revert to legacy calls, un-comment the
    //           prototypes immediately below.
    // 
    //        Declare Function cbGetStatus Lib "cbw32.dll" (ByVal BoardNum&, Status%, CurCount&, CurIndex&) As Long
    //        Declare Function cbStopBackground Lib "cbw32.dll" (ByVal BoardNum&) As Long
    // 
    //    Remove the following if using the above legacy function prototypes.
    [DllImport("cbw32.dll", EntryPoint="cbGetIOStatus")]
    static extern int cbGetStatus(int BoardNum, ref short Status, ref int CurCount, ref int CurIndex, int FunctionType);
    
    [DllImport("cbw32.dll", EntryPoint="cbStopIOBackground")]
    static extern int cbStopBackground(int BoardNum, int FunctionType);
    
    // *****************************************************************************
    [DllImport("cbw32.dll")]
    static extern int cbMemSetDTMode(int BoardNum, int Mode);
    
    [DllImport("cbw32.dll")]
    static extern int cbMemReset(int BoardNum);
    
    [DllImport("cbw32.dll")]
    static extern int cbMemRead(int BoardNum, ref short DataBuffer, int FirstPoint, int CBCount);
    
    [DllImport("cbw32.dll")]
    static extern int cbMemWrite(int BoardNum, ref short DataBuffer, int FirstPoint, int CBCount);
    
    [DllImport("cbw32.dll")]
    static extern int cbMemReadPretrig(int BoardNum, ref short DataBuffer, int FirstPoint, int CBCount);
    
    [DllImport("cbw32.dll")]
    static extern int cbRS485(int BoardNum, int Transmit, int Receive);
    
    [DllImport("cbw32.dll")]
    static extern int cbTIn(int BoardNum, int Chan, int CBScale, ref float TempValue, int Options);
    
    [DllImport("cbw32.dll")]
    static extern int cbTInScan(int BoardNum, int LowChan, int HighChan, int CBScale, ref float DataBuffer, int Options);
    
    [DllImport("cbw32.dll")]
    static extern int cbWinBufToArray(int MemHandle, ref short DataBuffer, int FirstPoint, int CBCount);
    
    [DllImport("cbw32.dll")]
    static extern int cbWinArrayToBuf(ref short DataBuffer, int MemHandle, int FirstPoint, int CBCount);
    
    [DllImport("cbw32.dll")]
    static extern int cbWinBufAlloc(int NumPoints);
    
    [DllImport("cbw32.dll")]
    static extern int cbWinBufFree(int MemHandle);
    
    [DllImport("cbw32.dll")]
    static extern int cbInByte(int BoardNum, int PortNum);
    
    [DllImport("cbw32.dll")]
    static extern int cbOutByte(int BoardNum, int PortNum, short PortVal);
    
    [DllImport("cbw32.dll")]
    static extern int cbInWord(int BoardNum, int PortNum);
    
    [DllImport("cbw32.dll")]
    static extern int cbOutWord(int BoardNum, int PortNum, short PortVal);
    
    // *****************************************************************************
    //    Legacy Function Prototypes: to revert to legacy calls, un-comment the
    //           prototypes immediately below.
    // 
    //       Declare Function cbGetConfig Lib "cbw32.dll" (ByVal InfoType&, ByVal BoardNum&, ByVal DevNum&, ByVal ConfigItem&, ByRef ConfigVal%) As Long
    // 
    //    Remove the following if using the above legacy function prototypes.
    [DllImport("cbw32.dll")]
    static extern int cbGetConfig(int InfoType, int BoardNum, int DevNum, int ConfigItem, ref int ConfigVal);
    
    // *****************************************************************************
    [DllImport("cbw32.dll")]
    static extern int cbSetConfig(int InfoType, int BoardNum, int DevNum, int ConfigItem, int ConfigVal);
    
    [DllImport("cbw32.dll")]
    static extern int cbToEngUnits(int BoardNum, int Range, short DataVal, ref float EngUnits);
    
    [DllImport("cbw32.dll")]
    static extern int cbFromEngUnits(int BoardNum, int Range, float EngUnits, ref short DataVal);
    
    [DllImport("cbw32.dll")]
    static extern int cbGetBoardName(int BoardNum, string BoardName);
    
    [DllImport("cbw32.dll")]
    static extern int cbSetTrigger(int BoardNum, int TrigType, short LowThreshold, short HighThreshold);
    
    
    [DllImport("cbw32.dll")]
    static extern int cbEnableEvent(int BoardNum, int EventType, int EventSize, int Callback, ref object UserData);
    
    [DllImport("cbw32.dll")]
    static extern int cbDisableEvent(int BoardNum, int EventType);

//        //Else
//// 
////   16-bit
//// 
////  Option Flags
//// 
////Global;
//const object FOREGROUND = 0;
////Global;
//const object BACKGROUND = 1;
////Global;
//const object SINGLEEXEC = 0;
////Global;
//const object CONTINUOUS = 2;
////Global;
//const object TIMED = 0;
////Global;
//const object EXTCLOCK = 4;
////Global;
//const object NOCONVERTDATA = 0;
////Global;
//const object CONVERTDATA = 8;
////Global;
//const object NODTCONNECT = 0;
////Global;
//const object DTCONNECT = 16;
////Global;
//const object DEFAULTIO = 0;
////Global;
//const object SINGLEIO = 32;
////Global;
//const object DMAIO = 64;
////Global;
//const object BLOCKIO = 96;
////Global;
//const object BYTEXFER = 0;
////Global;
//const object WORDXFER = 256;
////Global;
//const object INDIVIDUAL = 0;
////Global;
//const object SIMULTANEOUS = 512;
////Global;
//const object FILTER = 0;
////Global;
//const object NOFILTER = 1024;
////Global;
//const object NORMMEMORY = 0;
////Global;
//const object EXTMEMORY = 2048;
////Global;
//const object BURSTMODE = 4096;
////Global;
//const object NOTODINTS = 8192;
////Global;
//const object EXTTRIGGER = 16384;
////Global;
//const object NOCALIBRATEDATA = 32768;
////Global;
//const object CALIBRATEDATA = 0;

    
    //// 
    ////  16-bit function prototypes
    //// 
    //[DllImport("cbw.dll")]
    //static extern int cbAConvertData(void BoardNum, void Percent, void NumPoints, void &, void ADData, void Percent, void ChanTags, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbACalibrateData(void BoardNum, void Percent, void NumPoints, void &, void Gain, void Percent, void ADData, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbAConvertPretrigData(void BoardNum, void Percent, void PretrigCount, void &, void TotalCount, void &, void ADData, void Percent, void ChanTags, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbAIn(void BoardNum, void Percent, void Chan, void Percent, void Gain, void Percent, void DataValue, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbAInScan(
    //            void BoardNum, 
    //            void Percent, 
    //            void LowChan, 
    //            void Percent, 
    //            void HighChan, 
    //            void Percent, 
    //            void CBCount, 
    //            void &, 
    //            void CBRate, 
    //            void &, 
    //            void Gain, 
    //            void Percent, 
    //            void MemHandle, 
    //            void Percent, 
    //            void Options, 
    //            void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbALoadQueue(void BoardNum, void Percent, void ChanArray, void Percent, void GainArray, void Percent, void NumChans, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbAOut(void BoardNum, void Percent, void Chan, void Percent, void Gain, void Percent, void DataValue, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbAOutScan(
    //            void BoardNum, 
    //            void Percent, 
    //            void LowChan, 
    //            void Percent, 
    //            void HighChan, 
    //            void Percent, 
    //            void CBCount, 
    //            void &, 
    //            void CBRate, 
    //            void &, 
    //            void Gain, 
    //            void Percent, 
    //            void MemHandle, 
    //            void Percent, 
    //            void Options, 
    //            void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbAPretrig(
    //            void BoardNum, 
    //            void Percent, 
    //            void LowChan, 
    //            void Percent, 
    //            void HighChan, 
    //            void Percent, 
    //            void PretrigCount, 
    //            void &, 
    //            void CBCount, 
    //            void &, 
    //            void CBRate, 
    //            void &, 
    //            void Gain, 
    //            void Percent, 
    //            void MemHandle, 
    //            void Percent, 
    //            void Options, 
    //            void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbATrig(void BoardNum, void Percent, void Chan, void Percent, void TrigType, void Percent, void TrigValue, void Percent, void Gain, void Percent, void DataValue, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbC8254Config(void BoardNum, void Percent, void CounterNum, void Percent, void Config, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbC8536Config(void BoardNum, void Percent, void CounterNum, void Percent, void OutputControl, void Percent, void RecycleMode, void Percent, void Retrigger, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbC9513Config(
    //            void BoardNum, 
    //            void Percent, 
    //            void CounterNum, 
    //            void Percent, 
    //            void GateControl, 
    //            void Percent, 
    //            void CounterEdge, 
    //            void Percent, 
    //            void CountSource, 
    //            void Percent, 
    //            void SpecialGate, 
    //            void Percent, 
    //            void Reload, 
    //            void Percent, 
    //            void RecycleMode, 
    //            void Percent, 
    //            void BCDMode, 
    //            void Percent, 
    //            void CountDirec, 
    //            void Percent, 
    //            void OutputCtrl, 
    //            void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbC8536Init(void BoardNum, void Percent, void ChipNum, void Percent, void Ctr1Output, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbC9513Init(void BoardNum, void Percent, void ChipNum, void Percent, void FOutDivider, void Percent, void FOutSource, void Percent, void Compare1, void Percent, void Compare2, void Percent, void TimeOfDay, void Percent);
    
    //[DllImport("cbw.dll")]
    //static extern int cbCStoreOnInt(void BoardNum, void Percent, void IntCount, void Percent, void CntrControl, void Percent, void DataBuffer, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbCFreqIn(void BoardNum, void Percent, void SigSource, void Percent, void GateInterval, void Percent, void CBCount, void Percent, void Freq, void &);
    
   // [DllImport("cbw.dll")]
   // static extern int cbCIn(void BoardNum, void Percent, void CounterNum, void Percent, Any CBCount);
    
   // [DllImport("cbw.dll")]
   // static extern int cbCLoad(void BoardNum, void Percent, void RegNum, void Percent, void LoadValue, void Percent);
    
   // [DllImport("cbw.dll")]
   //public static extern int cbDBitIn(void BoardNum, void Percent, void PortType, void Percent, void BitNum, void Percent, void BitValue, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbDBitOut(void BoardNum, void Percent, void PortType, void Percent, void BitNum, void Percent, void BitValue, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbDConfigPort(void BoardNum, void Percent, void PortNum, void Percent, void Direction, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbDeclareRevision(void RevNum, void !);
    
   // [DllImport("cbw.dll")]
   // static extern int cbDIn(void BoardNum, void Percent, void PortNum, void Percent, void DataValue, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbDInScan(void BoardNum, void Percent, void PortNum, void Percent, void CBCount, void &, void CBRate, void &, void MemHandle, void Percent, void Options, void Percent);
    
   // [DllImport("cbw.dll")]
   //public static extern int cbDOut(void BoardNum, void Percent, void PortNum, void Percent, void DataValue, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbDOutScan(void BoardNum, void Percent, void PortNum, void Percent, void CBCount, void &, void CBRate, void &, void MemHandle, void Percent, void Options, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbErrHandling(void ErrReporting, void Percent, void ErrHandling, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbFileAInScan(void BoardNum, void Percent, void LowChan, void Percent, void HighChan, void Percent, void CBCount, void &, void CBRate, void &, void Gain, void Percent, void FileName, void Options, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbFileGetInfo(void FileName, void LowChan, void Percent, void HighChan, void Percent, void PretrigCount, void &, void TotalCount, void &, void CBRate, void &, Any Gain);
    
   // [DllImport("cbw.dll")]
   // static extern int cbFilePretrig(
   //             void BoardNum, 
   //             void Percent, 
   //             void LowChan, 
   //             void Percent, 
   //             void HighChan, 
   //             void Percent, 
   //             void PretrigCount, 
   //             void &, 
   //             void CBCount, 
   //             void &, 
   //             void CBRate, 
   //             void &, 
   //             void Gain, 
   //             void Percent, 
   //             void FileName, 
   //             void Options, 
   //             void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbFileRead(void FileName, void FirstPoint, void &, void NumPoints, void &, void DataBuffer, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbGetErrMsg(void ErrCode, void Percent, void ErrMsg);
    
   // [DllImport("cbw.dll")]
   // static extern int cbGetRevision(void DLLRevNum, void !, void VXDRevNum, void !);
    
   // [DllImport("cbw.dll")]
   // static extern int cbGetStatus(void BoardNum, void Percent, void Status, void Percent, void CurCount, void &, void CurIndex, void &);
    
   // [DllImport("cbw.dll")]
   // static extern int cbStopBackground(void BoardNum, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbMemSetDTMode(void BoardNum, void Percent, void Mode, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbMemReset(void BoardNum, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbMemRead(void BoardNum, void Percent, void DataBuffer, void Percent, void FirstPoint, void &, void CBCount, void &);
    
   // [DllImport("cbw.dll")]
   // static extern int cbMemWrite(void BoardNum, void Percent, void DataBuffer, void Percent, void FirstPoint, void &, void CBCount, void &);
    
   // [DllImport("cbw.dll")]
   // static extern int cbMemReadPretrig(void BoardNum, void Percent, void DataBuffer, void Percent, void FirstPoint, void &, void CBCount, void &);
    
   // [DllImport("cbw.dll")]
   // static extern int cbRS485(void BoardNum, void Percent, void Transmit, void Percent, void Receive, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbTIn(void BoardNum, void Percent, void Chan, void Percent, void CBScale, void Percent, void TempValue, void !, void Options, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbTInScan(void BoardNum, void Percent, void LowChan, void Percent, void HighChan, void Percent, void CBScale, void Percent, void DataBuffer, void !, void Options, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbWinBufToArray(void MemHandle, void Percent, void DataBuffer, void Percent, void FirstPoint, void &, void CBCount, void &);
    
   // [DllImport("cbw.dll")]
   // static extern int cbWinArrayToBuf(void DataBuffer, void Percent, void MemHandle, void Percent, void FirstPoint, void &, void CBCount, void &);
    
   // [DllImport("cbw.dll")]
   // static extern int cbWinBufAlloc(void NumPoints, void &);
    
   // [DllImport("cbw.dll")]
   // static extern int cbWinBufFree(void MemHandle, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbInByte(void BoardNum, void Percent, void PortNum, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbOutByte(void BoardNum, void Percent, void PortNum, void Percent, void PortVal, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbInWord(void BoardNum, void Percent, void PortNum, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbOutWord(void BoardNum, void Percent, void PortNum, void Percent, void PortVal, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbGetConfig(void InfoType, void Percent, void BoardNum, void Percent, void DevNum, void Percent, void ConfigItem, void Percent, void ConfigVal, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbSetConfig(void InfoType, void Percent, void BoardNum, void Percent, void DevNum, void Percent, void ConfigItem, void Percent, void ConfigVal, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbToEngUnits(void BoardNum, void Percent, void Range, void Percent, void DataVal, void Percent, void EngUnits, void !);
    
   // [DllImport("cbw.dll")]
   // static extern int cbFromEngUnits(void BoardNum, void Percent, void Range, void Percent, void EngUnits, void !, void DataVal, void Percent);
    
   // [DllImport("cbw.dll")]
   // static extern int cbGetBoardName(void BoardNum, void Percent, void BoardName);
    
   // [DllImport("cbw.dll")]
   // static extern int cbSetTrigger(void BoardNum, void Percent, void TrigType, void Percent, void LowThreshold, void Percent, void HighThreshold, void Percent);

//#endif

    }

}
