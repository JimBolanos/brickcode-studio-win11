// ---------------------------------------------------------------------------
// The bricks and the app logo, drawn with the Cairo-like layer.
//
// This is the drawing code of the Apple / Linux edition (bricks.inc) carried
// over line by line, so a brick looks the same on both. They were drawn from
// photographs of the real hardware: RCX yellow with three inputs and three
// outputs, Scout blue with the light-sensor barrel, NXT white with the orange
// enter button, EV3 white and grey with its button cluster lit red. The EV3
// carries no logo on purpose. The Powered Up hubs (BOOST, Technic, SPIKE
// Prime, Robot Inventor) follow them, with the logo plates left blank.
// ---------------------------------------------------------------------------

using System;

namespace BrickCode
{
    static class Bk
    {
        public static void Hex(Cr cr, string hex) { cr.Hex(hex); }

        public static void Rrect(Cr cr, double x, double y, double w, double h, double r)
        {
            cr.NewPath();
            if (r > w / 2) r = w / 2;
            if (r > h / 2) r = h / 2;
            cr.NewSubPath();
            cr.Arc(x + w - r, y + r, r, -Math.PI / 2, 0);
            cr.Arc(x + w - r, y + h - r, r, 0, Math.PI / 2);
            cr.Arc(x + r, y + h - r, r, Math.PI / 2, Math.PI);
            cr.Arc(x + r, y + r, r, Math.PI, 3 * Math.PI / 2);
            cr.ClosePath();
        }

        public static void Fill(Cr cr, string hex, double x, double y, double w, double h, double r)
        {
            cr.Hex(hex);
            if (r <= 0) { cr.NewPath(); cr.Rectangle(x, y, w, h); }
            else Rrect(cr, x, y, w, h, r);
            cr.Fill();
        }

        public static void Dot(Cr cr, string hex, double cx, double cy, double r)
        {
            cr.Hex(hex);
            cr.NewPath();
            cr.Arc(cx, cy, r, 0, 2 * Math.PI);
            cr.Fill();
        }

        public static void Text(Cr cr, string hex, double x, double y, double size,
                                bool bold, bool centre, string s)
        {
            cr.Hex(hex);
            cr.Text(x, y, size, bold, centre, s);
        }

        public static void Ellipse(Cr cr, string hex, double cx, double cy, double rx, double ry)
        {
            cr.Save();
            cr.NewPath();
            cr.Translate(cx, cy);
            cr.Scale(rx, ry);
            cr.Arc(0, 0, 1, 0, 2 * Math.PI);
            cr.Restore();
            cr.Hex(hex);
            cr.Fill();
        }

        /// How much of the card a brick takes up.
        public static double BkScale = 0.50;
        /// Every drawing is scaled to the same height, whatever its shape.
        const double BkH = 266.0;

        public static void BeginN(Cr cr, int w, int h, double x0, double x1, double y0, double y1)
        {
            double s = Math.Min(w / 210.0, h / 272.0) * BkScale * (BkH / (y1 - y0));
            cr.Translate(w / 2.0, h / 2.0);
            cr.Scale(s, s);
            cr.Translate(-(x0 + x1) / 2, -(y0 + y1) / 2);
        }

        static void Rgb(string hex, out double r, out double g, out double b)
        {
            int o = hex[0] == '#' ? 1 : 0;
            r = Convert.ToInt32(hex.Substring(o, 2), 16) / 255.0;
            g = Convert.ToInt32(hex.Substring(o + 2, 2), 16) / 255.0;
            b = Convert.ToInt32(hex.Substring(o + 4, 2), 16) / 255.0;
        }

        /// A rounded rectangle filled top to bottom, for the bezel and the foot.
        public static void Vgrad(Cr cr, string top, string bottom, double x, double y,
                                 double w, double h, double r)
        {
            double ar, ag, ab, br, bg, bb;
            Rgb(top, out ar, out ag, out ab);
            Rgb(bottom, out br, out bg, out bb);
            CrPattern p = cr.LinearPattern(0, y, 0, y + h);
            p.Stop(0, ar, ag, ab);
            p.Stop(1, br, bg, bb);
            cr.SetSource(p);
            if (r <= 0) { cr.NewPath(); cr.Rectangle(x, y, w, h); }
            else Rrect(cr, x, y, w, h, r);
            cr.Fill();
        }

        /// A closed polygon from x,y pairs.
        public static void Poly(Cr cr, string hex, double[] pt, int n)
        {
            cr.Hex(hex);
            cr.NewPath();
            cr.MoveTo(pt[0], pt[1]);
            for (int i = 1; i < n; i++) cr.LineTo(pt[i * 2], pt[i * 2 + 1]);
            cr.ClosePath();
            cr.Fill();
        }

        /// The red the EV3 buttons glow with: bright in the middle, gone at the edge.
        public static void Glow(Cr cr, double cx, double cy, double r)
        {
            CrPattern p = cr.RadialPattern(cx, cy, 0, cx, cy, r);
            p.StopA(0.00, 1.00, 0.945, 0.933, 1.0);
            p.StopA(0.25, 1.00, 0.294, 0.243, 0.95);
            p.StopA(1.00, 0.898, 0.188, 0.169, 0.0);
            cr.SetSource(p);
            cr.NewPath();
            cr.Arc(cx, cy, r, 0, 2 * Math.PI);
            cr.Fill();
        }

    public static void DrawLogo(Cr cr, int w, int h) {
        cr.Save();
        double s = Math.Min(w, h) / 512.0;
        cr.Translate((w - 512 * s) / 2, (h - 512 * s) / 2);
        cr.Scale(s, s);

        Bk.Fill(cr, "#14161B", 8, 8, 496, 496, 112);     // the tile
        Bk.Rrect(cr, 76, 76, 360, 360, 64);              // turquoise frame
        cr.Hex("#14C8B4");
        cr.SetLineWidth(20);
        cr.Stroke();

        Bk.Fill(cr, "#F4F6F8", 124, 124, 264, 164, 30);  // the face
        Bk.Fill(cr, "#14161B", 188, 168, 28, 34, 9);
        Bk.Fill(cr, "#14161B", 296, 168, 28, 34, 9);
        cr.NewPath();                                    // smile
        cr.MoveTo(198, 232);
        cr.CurveTo(236.7, 260, 275.3, 260, 314, 232);
        cr.SetLineWidth(18);
        cr.SetCapRound();
        cr.Stroke();

        cr.NewPath();                                    // ring, square, play
        cr.Arc(164, 362, 34, 0, 2 * Math.PI);
        cr.Hex("#0085F3");
        cr.SetLineWidth(16);
        cr.Stroke();
        Bk.Fill(cr, "#14C8B4", 222, 328, 68, 68, 18);
        cr.NewPath();
        cr.MoveTo(332, 328);
        cr.LineTo(386, 362);
        cr.LineTo(332, 396);
        cr.ClosePath();
        cr.Hex("#00B044");
        cr.Fill();
        cr.NewPath();                                    // round its corners
        cr.MoveTo(332, 328);
        cr.LineTo(386, 362);
        cr.LineTo(332, 396);
        cr.ClosePath();
        cr.SetLineWidth(12);
        cr.SetJoinRound();
        cr.Stroke();

        cr.Restore();
    }

    /* ------------------------------------------------------------------ RCX */
    /* A stud seen almost from above: its side, its face and a little shine. */
    static void Stud(Cr cr, string side, string face, string shine, double x, double y) {
        Bk.Dot(cr, side, x, y + 7, 27);
        Bk.Dot(cr, face, x, y, 27);
        Bk.Hex(cr, shine);
        cr.SetLineWidth(4);
        cr.NewPath();
        cr.Arc(x, y, 21, Math.PI * 0.95, Math.PI * 1.75);
        cr.Stroke();
    }

    /* Laid out in the pixels of the photograph it was measured on: six studs
     * across, inputs above the screen and outputs below it. */
    public static void DrawRcx(Cr cr, int w, int h) {
        cr.Save();
        Bk.BeginN(cr, w, h, 32, 728, 68, 1075);

        Bk.Fill(cr, "#B8930C", 52, 84, 656, 991, 22);    /* the edge below */
        Bk.Fill(cr, "#B8930C", 32, 822, 696, 253, 16);
        Bk.Fill(cr, "#F4C81B", 52, 74, 656, 990, 22);    /* the yellow face */
        Bk.Fill(cr, "#D9AE12", 42, 392, 676, 246, 8);    /* the middle panel */
        Bk.Fill(cr, "#F7CE24", 42, 396, 676, 236, 8);
        Bk.Fill(cr, "#D9AE12", 32, 810, 696, 254, 16);   /* the wider foot */
        Bk.Fill(cr, "#F4C81B", 32, 816, 696, 248, 16);

        Bk.Fill(cr, "#161618", 135, 68, 206, 38, 10);    /* the infrared window */
        Bk.Fill(cr, "#161618", 419, 68, 209, 38, 10);
        Bk.Fill(cr, "#0C0C0D", 338, 68, 84, 74, 18);
        Bk.Fill(cr, "#4A4C50", 396, 80, 8, 46, 4);

        for (int i = 0; i < 6; i++)
            Stud(cr, "#B8930C", "#F9D431", "#FFE98A", 170 + i * 84, 178);

        for (int side = 0; side < 2; side++) {           /* slots on the sides */
            Bk.Fill(cr, "#8F7209", 66 + side * 596, 276, 32, 64, 7);
            Bk.Fill(cr, "#8F7209", 66 + side * 596, 686, 32, 64, 7);
        }

        for (int port = 0; port < 3; port++) {
            Bk.Fill(cr, "#666967", 129 + port * 168, 222, 166, 166, 6);   /* 1 2 3 */
            Bk.Fill(cr, "#18191B", 129 + port * 168, 640, 166, 166, 6);   /* A B C */
        }
        for (int i = 0; i < 6; i++)
            for (int row = 0; row < 2; row++) {
                Stud(cr, "#424442", "#7B7E7C", "#A9ACAA", 170 + i * 84, 262 + row * 82);
                Stud(cr, "#050506", "#28292C", "#60636A", 170 + i * 84, 680 + row * 82);
            }

        for (int port = 0; port < 3; port++) {
            string[] ins = { "1", "2", "3" };
            string[] outs = { "A", "B", "C" };
            Bk.Text(cr, "#141416", 246 + port * 134, 440, 46, true, true, ins[port]);
            Bk.Text(cr, "#141416", 246 + port * 134, 622, 46, true, true, outs[port]);
        }

        Bk.Text(cr, "#141416", 122, 422, 32, true, true, "View");
        Bk.Text(cr, "#141416", 638, 422, 32, true, true, "Prgm");
        Bk.Text(cr, "#141416", 122, 535, 30, true, true, "On-Off");
        Bk.Text(cr, "#141416", 638, 535, 32, true, true, "Run");
        string[] edge = { "#000000", "#7D807D", "#8E1B17", "#0E6A31" };
        string[] face = { "#29292C", "#C3C6C2", "#D7332D", "#1C9C4B" };
        for (int i = 0; i < 4; i++) {
            Bk.Fill(cr, edge[i], 80 + i % 2 * 514, 442 + i / 2 * 114, 86, 46, 13);
            Bk.Fill(cr, face[i], 80 + i % 2 * 514, 434 + i / 2 * 114, 86, 46, 13);
        }

        Bk.Hex(cr, "#3A3F37");                           /* the screen */
        cr.NewPath();
        cr.MoveTo(208, 462);
        cr.CurveTo(300, 446, 460, 446, 552, 462);
        cr.LineTo(552, 562);
        cr.CurveTo(460, 578, 300, 578, 208, 562);
        cr.ClosePath();
        cr.Fill();
        Bk.Fill(cr, "#AEB9A8", 222, 466, 316, 92, 12);
        Bk.Dot(cr, "#2F3629", 428, 486, 9);              /* the running figure */
        Bk.Hex(cr, "#2F3629");
        cr.SetLineWidth(8);
        cr.SetCapRound();
        cr.NewPath();
        cr.MoveTo(428, 499); cr.LineTo(428, 524);
        cr.MoveTo(428, 505); cr.LineTo(411, 517);
        cr.MoveTo(428, 505); cr.LineTo(448, 511);
        cr.MoveTo(428, 524); cr.LineTo(412, 544);
        cr.MoveTo(428, 524); cr.LineTo(446, 542);
        cr.Stroke();
        Bk.Fill(cr, "#2F3629", 488, 482, 12, 62, 3);     /* the program number */

        for (int i = 0; i < 6; i++)                      /* the studs of the foot */
            for (int row = 0; row < 3; row++)
                if (row == 0 || i < 2 || i > 3)
                    Stud(cr, "#B8930C", "#F9D431", "#FFE98A",
                            170 + i * 84, 852 + row * 88);
        Bk.Fill(cr, "#D9AE12", 318, 906, 124, 116, 10);  /* plain: no logo */
        Bk.Fill(cr, "#F7CE24", 322, 908, 116, 108, 8);

        cr.Save();
        cr.Translate(66, 940);
        cr.Rotate(Math.PI / 2);
        Bk.Text(cr, "#141416", 0, 0, 46, true, true, "RCX");
        cr.Restore();

        cr.Restore();
    }

    /* From photographs of the real one, on the same box as the RCX, with rounded
     * corners at the top, corners cut at the foot, and the reliefs of its case,
     * with a straight shaded strip from ear to ear.
     * The infrared window reaches the top. */
    static void ScoutCase(Cr cr, string hex, double dy) {
        cr.Hex(hex);
        cr.NewPath();
        cr.Save();
        cr.Translate(0, dy);
        cr.MoveTo(150, 94); cr.LineTo(610, 94);
        cr.LineTo(624, 70);
        cr.LineTo(672, 74);
        cr.CurveTo(704, 78, 718, 100, 718, 140);
        cr.LineTo(718, 440); cr.LineTo(728, 452); cr.LineTo(728, 718);
        cr.LineTo(718, 730); cr.LineTo(718, 1022);
        cr.LineTo(640, 1066);                    /* the foot corners are cut */
        cr.LineTo(120, 1066);
        cr.LineTo(42, 1022); cr.LineTo(42, 730);
        cr.LineTo(32, 718); cr.LineTo(32, 452); cr.LineTo(42, 440);
        cr.LineTo(42, 140);
        cr.CurveTo(42, 100, 56, 78, 88, 74);
        cr.LineTo(136, 70);
        cr.ClosePath();
        cr.Restore();
        cr.Fill();
    }
    public static void DrawScout(Cr cr, int w, int h) {
        cr.Save();
        BeginN(cr, w, h, 32, 728, 68, 1075);
        ScoutCase(cr, "#125493", 9);
        Fill(cr, "#1758A2", 134, 69, 492, 40, 0);      /* the shaded strip on top */
        ScoutCase(cr, "#1F7CD4", 0);
        for (int side = -1; side <= 1; side += 2) {      /* the square base under the cuts */
            cr.Hex("#1763AC");
            cr.NewPath();
            cr.MoveTo(380 + side * 334, 1018);
            cr.LineTo(380 + side * 256, 1066);
            cr.LineTo(380 + side * 256, 1075);
            cr.LineTo(380 + side * 334, 1075);
            cr.ClosePath();
            cr.Fill();
        }
        Fill(cr, "#4A9EE6", 34, 452, 692, 4, 0);      /* the ledges of the middle */
        Fill(cr, "#176BBA", 34, 716, 692, 5, 0);
        for (int side = -1; side <= 1; side += 2) {      /* the reliefs of the top corners */
            cr.Hex("#3593E2");
            cr.NewPath();
            cr.MoveTo(380 + side * 334, 160);
            cr.CurveTo(380 + side * 334, 112, 380 + side * 318, 86, 380 + side * 284, 82);
            cr.LineTo(380 + side * 250, 80);
            cr.ClosePath();
            cr.Fill();
        }
        for (int side = 0; side < 2; side++) {
            double[] y = { 199, 368, 705, 883 };
            for (int i = 0; i < 4; i++) {
                Fill(cr, "#0D4378", 52 + side * 619, y[i], 37, 64, 5);
                Fill(cr, "#1968B8", 60 + side * 619, y[i] + 14, 21, 36, 9);
            }
        }
        double[,] stud = { { 249, 123 }, { 503, 123 }, { 503, 183 }, { 589, 183 } };
        for (int i = 0; i < 4; i++)
            Stud(cr, "#135C9F", "#2E8CE2", "#7CC0F8", stud[i, 0], stud[i, 1]);

        Fill(cr, "#0C0D0F", 307, 90, 146, 214, 46);
        Fill(cr, "#0C0D0F", 307, 68, 146, 90, 26);    /* up to the very top */
        Fill(cr, "#22252A", 326, 80, 108, 90, 22);
        Fill(cr, "#3A3E45", 318, 130, 10, 108, 5);
        Fill(cr, "#8F9BA6", 318, 252, 38, 14, 7);

        cr.SetCapRound();
        cr.SetLineWidth(6);
        cr.Hex("#FFFFFF");
        cr.NewPath();
        cr.Arc(154, 128, 10, 0, 2 * Math.PI);
        for (int i = 0; i < 8; i++) {
            double a = i * Math.PI / 4;
            cr.MoveTo(154 + 17 * Math.Cos(a), 128 + 17 * Math.Sin(a));
            cr.LineTo(154 + 23 * Math.Cos(a), 128 + 23 * Math.Sin(a));
        }
        cr.Stroke();
        Dot(cr, "#135C9F", 160, 182, 25);
        Dot(cr, "#F4E53A", 160, 180, 15);
        Dot(cr, "#FFFBC4", 156, 176, 5);
        double[,] hole = { { 246, 182 }, { 338, 346 }, { 422, 346 } };
        for (int i = 0; i < 3; i++) {
            Dot(cr, "#3A92E0", hole[i, 0], hole[i, 1], 26);
            Dot(cr, "#0F4C92", hole[i, 0], hole[i, 1], 19);
            Dot(cr, "#74838C", hole[i, 0], hole[i, 1] + 2, 12);
        }

        for (int side = -1; side <= 1; side += 2) {
            double x = 380 + side * 174;
            Fill(cr, "#C79600", x - 88, 224, 176, 170, 4);
            Fill(cr, "#F7C316", x - 88, 220, 176, 170, 4);
            Fill(cr, "#050506", x - 88, 742, 176, 170, 4);
            Fill(cr, "#18191B", x - 88, 738, 176, 170, 4);
            for (int row = 0; row < 2; row++)
                for (int i = -1; i <= 1; i += 2) {
                    Stud(cr, "#BB8E00", "#FFD02C", "#FFE98A", x + i * 43, 259 + row * 86);
                    Stud(cr, "#050506", "#28292C", "#60636A", x + i * 43, 781 + row * 87);
                }
        }
        Text(cr, "#FFFFFF", 90,  321, 46, true, true, "1");
        Text(cr, "#FFFFFF", 674, 310, 46, true, true, "2");
        Text(cr, "#FFFFFF", 90,  826, 46, true, true, "A");
        Text(cr, "#FFFFFF", 674, 810, 46, true, true, "B");
        Text(cr, "#FFFFFF", 258, 432, 36, true, true, "Motion");
        Text(cr, "#FFFFFF", 392, 432, 36, true, true, "Touch");
        Text(cr, "#FFFFFF", 515, 432, 36, true, true, "Light");
        Text(cr, "#FFFFFF", 130, 462, 33, true, true, "Select");
        Text(cr, "#FFFFFF", 628, 450, 33, true, true, "Change");
        Text(cr, "#FFFFFF", 132, 580, 33, true, true, "On-Off");
        Text(cr, "#FFFFFF", 646, 564, 33, true, true, "Run");
        Text(cr, "#FFFFFF", 232, 710, 38, true, true, "Time");
        Text(cr, "#FFFFFF", 382, 709, 50, true, true, "SCOUT");
        Text(cr, "#FFFFFF", 540, 708, 38, true, true, "FX");
        string[] edges = { "#000000", "#8A8F91", "#8E1B17", "#0A5C2B" };
        string[] faces = { "#202226", "#D3D6D4", "#D7332D", "#169248" };
        int[] bx = { 84, 606, 86, 606 }, by = { 486, 472, 604, 588 };
        for (int i = 0; i < 4; i++) {
            Fill(cr, edges[i], bx[i], by[i] + 8, 86, 46, 9);
            Fill(cr, faces[i], bx[i], by[i], 86, 46, 9);
        }
        Fill(cr, "#12263A", 208, 456, 346, 208, 10);
        Fill(cr, "#8A9C8D", 218, 466, 326, 188, 6);
        Fill(cr, "#657767", 314, 474, 3, 130, 0);
        Fill(cr, "#657767", 428, 474, 3, 130, 0);
        Fill(cr, "#657767", 224, 608, 314, 3, 0);
        Text(cr, "#34423A", 267, 492, 22, true, true, "Forward");
        Text(cr, "#34423A", 372, 492, 22, true, true, "Reverse");
        string[] mode = { "Seek Light", "Avoid", "Wait for", "Bounce" };
        for (int i = 0; i < 4; i++)
            Text(cr, "#34423A", 486, 492 + i * 28, 21, true, true, mode[i]);
        Dot(cr, "#34423A", 252, 631, 10);
        Fill(cr, "#34423A", 364, 619, 16, 24, 3);
        for (int side = -1; side <= 1; side += 2)
            for (int up = -1; up <= 1; up += 2) {
                double x = 380 + side * 43, y = 820 + up * 49;
                double[] tri = { x, y + up * 24, x + 27, y - up * 20, x - 27, y - up * 20 };
                Poly(cr, "#98A6AD", tri, 3);
            }
        for (int i = 0; i < 4; i++)
            for (int row = 0; row < 2; row++) {
                double[] x = { 163, 249, 511, 597 };
                Stud(cr, "#135C9F", "#2E8CE2", "#7CC0F8", x[i], 953 + row * 82);
            }
        /* plain: no logo */
        Fill(cr, "#176BBA", 320, 966, 120, 84, 6);
        Fill(cr, "#2787DD", 324, 968, 112, 76, 4);
        cr.Restore();
    }

    /* ------------------------------------------------------------------ NXT */
    /* Laid out in the pixels of the photograph it was measured on. The NXT
     * Screen window puts the live LCD and the keys on this drawing, so it uses
     * these numbers too. */
    public const double NxtX0 = 128, NxtX1 = 763, NxtY0 = 131, NxtY1 = 1095;

    /* an arrow key with soft corners; tip is the pointed end, base the flat one */
    static void NxtArrow(Cr cr, double tip, double flat) {
        cr.NewPath();
        cr.MoveTo(tip, 682);
        cr.LineTo(flat, 636);
        cr.LineTo(flat, 728);
        cr.ClosePath();
    }

    public static void DrawNxt(Cr cr, int w, int h) {
        cr.Save();
        Bk.BeginN(cr, w, h, NxtX0, NxtX1, NxtY0, NxtY1);

        Bk.Fill(cr, "#66696E", 178, 131, 530, 90, 16);   /* A B C and USB */
        Bk.Fill(cr, "#54575C", 574, 140, 4, 52, 2);
        Bk.Fill(cr, "#66696E", 150, 990, 585, 105, 18);  /* 1 2 3 4 */
        {
            string[] outs = { "A", "B", "C" }, ins = { "1", "2", "3", "4" };
            for (int i = 0; i < 3; i++)
                Bk.Text(cr, "#E4E6E9", 262 + i * 124, 178, 40, true, true, outs[i]);
            Bk.Text(cr, "#E4E6E9", 640, 176, 32, true, true, "USB");
            for (int i = 0; i < 4; i++)
                Bk.Text(cr, "#E4E6E9", 240 + i * 137, 1076, 40, true, true, ins[i]);
        }

        for (int edge = 1; edge >= 0; edge--) {          /* shade, then white */
            string c = edge == 1 ? "#B7BBC0" : "#EDEFF1";
            double d = edge == 1 ? 8 : 0;
            Bk.Fill(cr, c, 156, 192 + d, 572, 833, 30);
            Bk.Fill(cr, c, 141, 288 + d, 40, 192, 18);   /* the side ridges */
            Bk.Fill(cr, c, 128, 694 + d, 48, 212, 20);
            Bk.Fill(cr, c, 704, 294 + d, 43, 192, 18);
            Bk.Fill(cr, c, 716, 694 + d, 47, 212, 20);
        }

        Bk.Fill(cr, "#D3D6DA", 244, 274, 408, 280, 22);  /* the screen */
        Bk.Fill(cr, "#34393A", 256, 286, 384, 256, 14);
        Bk.Fill(cr, "#9DBA8C", 266, 296, 364, 236, 8);

        for (int i = 0; i < 4; i++)                      /* speaker slots */
            Bk.Fill(cr, "#4C5055", 700, 572 + i * 34, 30, 11, 5);

        Bk.Fill(cr, "#CED1D5", 444, 554, 7, 74, 3);
        Bk.Fill(cr, "#D0D3D7", 388, 624, 117, 216, 22);  /* the well of the keys */
        Bk.Fill(cr, "#E4E6E9", 393, 629, 107, 206, 18);
        Bk.Fill(cr, "#B95E0C", 401, 640, 91, 93, 12);    /* enter */
        Bk.Fill(cr, "#EF8019", 401, 636, 91, 90, 12);
        Bk.Fill(cr, "#60646A", 400, 767, 91, 62, 14);    /* back */
        Bk.Fill(cr, "#8E9196", 400, 767, 91, 56, 14);

        cr.SetJoinRound();  /* the arrows, outward */
        for (int i = 0; i < 2; i++) {
            double tip = i == 1 ? 606 : 285, flat = i == 1 ? 535 : 356;
            NxtArrow(cr, tip, flat);
            Bk.Hex(cr, "#70747A");
            cr.SetLineWidth(18);
            cr.Stroke();
            NxtArrow(cr, tip, flat);
            Bk.Hex(cr, "#C3C6CB");
            cr.Fill();
            NxtArrow(cr, tip, flat);
            cr.SetLineWidth(8);
            cr.Stroke();
        }

        Bk.Fill(cr, "#D3D6DA", 404, 866, 85, 89, 6);     /* plain: no logo */
        Bk.Fill(cr, "#E9EBED", 408, 870, 77, 81, 4);

        Bk.Text(cr, "#54575C", 232, 1002, 62, true, true, "N");
        Bk.Text(cr, "#54575C", 289, 1002, 62, true, true, "X");
        Bk.Text(cr, "#54575C", 344, 1002, 62, true, true, "T");

        cr.Restore();
    }

    /* ------------------------------------------------------------------ EV3 */

    /* A rounded rectangle filled top to bottom, for the bezel and the foot. */

    /* A closed polygon from x,y pairs. */

    /* The red the buttons glow with: bright in the middle, gone at the edge. */

    public static void DrawEv3(Cr cr, int w, int h) {
        cr.Save();
        Bk.BeginN(cr, w, h, 6, 170, 0, 254);

        /* the ridges either side, behind the body */
        Bk.Fill(cr, "#E4E5E7", 6,   49, 14, 159, 3);
        Bk.Fill(cr, "#E4E5E7", 156, 49, 14, 159, 3);

        Bk.Fill(cr, "#B9BABD", 15, 3, 142, 251, 9);      /* the edge below */

        /* the body: white, a grey bezel over the screen, a darker foot */
        cr.Save();
        Bk.Rrect(cr, 15, 0, 142, 252, 9);
        cr.Clip();
        Bk.Vgrad(cr, "#F7F7F8", "#ECECEE", 15, 0,   142, 252, 0);
        Bk.Vgrad(cr, "#E2E3E5", "#C9CACD", 15, 0,   142, 118, 0);
        Bk.Fill(cr, "#C3C4C7", 15, 112, 142, 6, 0);
        Bk.Vgrad(cr, "#B2B3B6", "#9FA0A4", 15, 218, 142, 34, 0);
        Bk.Fill(cr, "#A5A6A9", 15, 218, 142, 1.6, 0);
        cr.Restore();

        /* the screen: a black window with a grey LCD in it */
        Bk.Fill(cr, "#1A1A1B", 28, 22, 116, 70, 6);
        Bk.Fill(cr, "#3E4041", 37, 26, 98, 62, 1.5);
        Bk.Fill(cr, "#575A5B", 38, 27, 96, 60, 1);
        Bk.Text(cr, "#1C1E1E", 86, 31.6, 5.6, true, true, "EV3");
        cr.NewPath();
        Bk.Hex(cr, "#1C1E1E");                           /* battery and rules */
        cr.SetLineWidth(0.7);
        Bk.Rrect(cr, 120, 28.2, 12, 4.4, 1);
        cr.Stroke();
        cr.NewPath();
        cr.Rectangle(121.2, 29.3, 8.4, 2.2);
        cr.Fill();
        cr.MoveTo(38, 34);   cr.LineTo(134, 34);
        cr.MoveTo(38, 46);   cr.LineTo(121, 46);
        cr.Stroke();
        cr.NewPath();
        Bk.Rrect(cr, 123, 47.5, 6, 38, 1);               /* scroll bar */
        cr.Stroke();
        cr.NewPath();
        cr.Rectangle(124, 48.6, 4, 3.4);
        cr.Fill();

        /* the four tabs: run, files, apps, settings */
        cr.SetLineWidth(0.9);
        cr.SetJoinRound();
        cr.SetCapRound();
        cr.NewPath();                              /* the open one, run */
        cr.MoveTo(44, 45.5);  cr.LineTo(44, 39);
        cr.Arc(46, 39, 2, Math.PI, 3 * Math.PI / 2);
        cr.LineTo(59, 37);
        cr.Arc(59, 39, 2, -Math.PI / 2, 0);
        cr.LineTo(61, 45.5);
        cr.Stroke();
        for (int i = 0; i < 3; i++) {
            cr.NewPath();
            Bk.Rrect(cr, 66 + i * 20, 37, 15, 8.5, 2);
            cr.Stroke();
        }
        cr.NewPath();
        cr.Arc(52.5, 41.4, 3, 0, 2 * Math.PI);       /* run: circle + triangle */
        cr.Stroke();
        cr.NewPath();
        cr.MoveTo(51.6, 39.9); cr.LineTo(54.4, 41.4);
        cr.LineTo(51.6, 42.9); cr.ClosePath();
        cr.Fill();
        cr.NewPath();                              /* files: a page */
        cr.MoveTo(71, 39);     cr.LineTo(75.2, 39);
        cr.LineTo(77, 40.8);   cr.LineTo(77, 44);
        cr.LineTo(71, 44);     cr.ClosePath();
        cr.Stroke();
        cr.NewPath();                              /* apps: a grid */
        for (int r = 0; r < 2; r++)
            for (int c = 0; c < 3; c++) {
                cr.MoveTo(91 + c * 3,     39.4 + r * 3.5);
                cr.LineTo(92.6 + c * 3,   39.4 + r * 3.5);
            }
        cr.Stroke();
        cr.NewPath();                              /* settings: a wrench */
        cr.MoveTo(109.6, 43.6); cr.LineTo(116, 38.4);
        cr.Stroke();
        cr.NewPath();
        cr.Arc(117.2, 38.2, 1.5, 0, 2 * Math.PI);
        cr.Stroke();
        cr.NewPath();

        /* the little grey tab, with a corner cut off it */
        {
            double[] tab = { 24, 122,  58, 122,  58, 133,  54, 137,  24, 137 };
            Bk.Poly(cr, "#C7C8CB", tab, 5);
        }

        /* the buttons: an octagon of up and down, a pill either side, a square
         * in the middle */
        {
            double[] outer = { 71,130, 77,128, 95,128, 101,130, 109,138,
                                   109,190, 101,198, 95,200, 77,200, 71,198,
                                   63,190, 63,138 };
            double[] inner = { 72,132, 78,130, 94,130, 100,132, 107,139,
                                   107,189, 100,196, 94,198, 78,198, 72,196,
                                   65,189, 65,139 };
            Bk.Poly(cr, "#3A3A3D", outer, 12);
            Bk.Poly(cr, "#C5C6C9", inner, 12);
        }
        Bk.Fill(cr, "#3A3A3D", 39,  152, 37, 24, 12);
        Bk.Fill(cr, "#C5C6C9", 41,  154, 33, 20, 10);
        Bk.Fill(cr, "#3A3A3D", 104, 152, 31, 24, 12);
        Bk.Fill(cr, "#C5C6C9", 106, 154, 27, 20, 10);
        Bk.Fill(cr, "#3A3A3D", 76,  152.5, 24, 24, 5);
        Bk.Fill(cr, "#E9EAEC", 78,  154.5, 20, 20, 3.4);
        Bk.Fill(cr, "#B7B8BB", 79.4, 155.9, 17.2, 17.2, 2);

        /* lit red from underneath, in the gaps either side of the middle */
        Bk.Glow(cr, 66.5, 163.5, 9);
        Bk.Glow(cr, 105.5, 163.5, 9);
        Bk.Hex(cr, "#FF5A4D");
        cr.SetLineWidth(1.1);
        cr.SetCapRound();
        cr.NewPath();
        cr.MoveTo(63, 163.5);  cr.LineTo(77, 163.5);
        cr.MoveTo(99, 163.5);  cr.LineTo(113, 163.5);
        cr.Stroke();
        cr.NewPath();

        /* the name, pressed into the foot: a shade under, a highlight over */
        Bk.Text(cr, "#8F9094", 23, 236.5, 14.5, true, false, "EV3");
        cr.NewPath();
        Bk.Text(cr, "#E1E2E4", 23, 235.4, 14.5, true, false, "EV3");
        cr.NewPath();

        cr.Restore();
    }

        // ---- the Powered Up hubs ------------------------------------------

        public static void Ring(Cr cr, string hex, double cx, double cy, double r, double width) {
            Hex(cr, hex);
            cr.SetLineWidth(width);
            cr.NewPath();
            cr.Arc(cx, cy, r, 0, 2 * Math.PI);
            cr.Stroke();
        }

        /* One lit LED of the matrix: white, with a soft cold halo so it reads as
         * light on a white hub. */
        public static void LedGlow(Cr cr, double cx, double cy, double r) {
            CrPattern p = cr.RadialPattern(cx, cy, 0, cx, cy, r);
            p.StopA(0.00, 1.00, 1.00, 1.00, 1.0);
            p.StopA(0.45, 0.74, 0.86, 1.00, 0.70);
            p.StopA(1.00, 0.62, 0.78, 0.98, 0.0);
            cr.SetSource(p);
            cr.NewPath();
            cr.Arc(cx, cy, r, 0, 2 * Math.PI);
            cr.Fill();

        }

        /* The Robot Inventor and the SPIKE Prime hub are the same hub in two
         * colours: teal port housings on the one, yellow on the other. */
        static void DrawPupHub(Cr cr, int w, int h, string side, string sideDark) {
            string[] smile = { "11011", "11011", "00000", "10001", "01110" };
            cr.Save();
            BeginN(cr, w, h, 5, 179, 0, 257);

            /* the port housings, showing either side of the body */
            Fill(cr, side, 5,   26, 10, 78, 3);
            Fill(cr, side, 169, 26, 10, 78, 3);
            Fill(cr, side, 5,   150, 10, 78, 3);
            Fill(cr, side, 169, 150, 10, 78, 3);
            Fill(cr, sideDark, 5,   60, 10, 10, 1);
            Fill(cr, sideDark, 169, 60, 10, 10, 1);
            Fill(cr, sideDark, 5,   184, 10, 10, 1);
            Fill(cr, sideDark, 169, 184, 10, 10, 1);

            Fill(cr, "#BDBFC3", 10, 3, 164, 254, 11);      /* the edge below */
            cr.Save();
            Rrect(cr, 10, 0, 164, 254, 11);
            cr.Clip();
            Vgrad(cr, "#FBFBFC", "#EEEFF1", 10, 0, 164, 254, 0);
            cr.Restore();

            /* the screw holes in the corners */
            double[,] hole = { {23, 13}, {161, 13}, {23, 241}, {161, 241} };
            for (int i = 0; i < 4; i++) {
                Dot(cr, "#D3D5D9", hole[i, 0], hole[i, 1], 6.6);
                Dot(cr, "#B4B7BC", hole[i, 0], hole[i, 1], 4.6);
                Dot(cr, "#E7E8EA", hole[i, 0] + 0.6, hole[i, 1] + 0.8, 3.4);
            }

            /* where the logo sits: a plain square, left blank */
            Fill(cr, "#E1E3E6", 39, 24, 21, 21, 2.5);
            Fill(cr, "#F4F5F6", 40.2, 25.2, 18.6, 18.6, 1.8);

            /* the Bluetooth button: a grey ring with the rune faintly on it */
            Dot(cr, "#F7F8F9", 144, 35, 12.5);
            Ring(cr, "#C3C6CB", 144, 35, 12.5, 2.2);
            Hex(cr, "#C9CCD1");
            cr.SetLineWidth(1.1);
            cr.SetCapRound();
            cr.SetJoinRound();
            cr.NewPath();
            cr.MoveTo(140.5, 31.5); cr.LineTo(147, 38);
            cr.LineTo(143.5, 41);   cr.LineTo(143.5, 29);
            cr.LineTo(147, 32);     cr.LineTo(140.5, 38.5);
            cr.Stroke();

            /* the port letters down both edges */
            string[] left = { "A", "C", "E" }, right = { "B", "D", "F" };
            for (int i = 0; i < 3; i++) {
                Text(cr, "#D2D4D8", 23,  84 + i * 46, 9, true, true, left[i]);
                cr.NewPath();
                Text(cr, "#D2D4D8", 161, 84 + i * 46, 9, true, true, right[i]);
                cr.NewPath();
            }

            /* the 5 x 5 light matrix, smiling */
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++) {
                    double x = 52 + c * 16.4, y = 74 + r * 16.4;
                    if (smile[r][c] == '1') {
                        LedGlow(cr, x + 6.5, y + 6.5, 12);
                        Fill(cr, "#FFFFFF", x, y, 13, 13, 2.6);
                    } else {
                        Fill(cr, "#DFE2E6", x, y, 13, 13, 2.6);
                    }
                }

            /* the foot: left and right arrows in one pill, the centre button
             * standing out of it */
            Fill(cr, "#D6D9DD", 34, 205, 116, 24, 12);
            Fill(cr, "#F6F7F8", 35.2, 206.2, 113.6, 21.6, 10.8);
            Hex(cr, "#C2C5CA");
            cr.SetLineWidth(1.3);
            cr.NewPath();
            cr.MoveTo(52, 213.5); cr.LineTo(47.5, 217); cr.LineTo(52, 220.5);
            cr.MoveTo(132, 213.5); cr.LineTo(136.5, 217); cr.LineTo(132, 220.5);
            cr.Stroke();
            Dot(cr, "#E9EBEE", 92, 217, 19.5);
            Ring(cr, "#BFC2C7", 92, 217, 17.2, 3.2);
            Dot(cr, "#FDFDFD", 92, 217, 14.6);
            Dot(cr, "#F1F2F4", 92, 219, 10);
            Dot(cr, "#FFFFFF", 91, 215.5, 8.5);

            cr.Restore();
        }

        public static void DrawInventor(Cr cr, int w, int h) {
            DrawPupHub(cr, w, h, "#1A9C95", "#127A74");
        }

        public static void DrawSpike(Cr cr, int w, int h) {
            DrawPupHub(cr, w, h, "#F4C20D", "#C89A00");
        }

        /* ------------------------------------------------------------ Technic Hub */

        static void Tab(Cr cr, double x, double y0, double y1) {
            Fill(cr, "#8E9298", x, y0, 22, y1 - y0, 4);
            Fill(cr, "#A3A7AC", x + 1.2, y0 + 1.2, 19.6, y1 - y0 - 2.4, 3.2);
            Fill(cr, "#7C8086", x + 5, y0 + 20, 12, y1 - y0 - 40, 2);   /* the recess */
            double[] hy = { y0 + 11, y1 - 11 };
            for (int i = 0; i < 2; i++) {
                Dot(cr, "#6F737A", x + 11, hy[i], 7.4);
                Dot(cr, "#F2F3F5", x + 11, hy[i], 4.8);
            }
        }

        public static void DrawTechnic(Cr cr, int w, int h) {
        cr.Save();
        BeginN(cr, w, h, -18.7, 191.3, -24, 236);

        /* the mounting tabs, behind the body */
        Tab(cr, 0,   1,   62);
        Tab(cr, 154.4, 1,   62);
        Tab(cr, 0,   140, 201);
        Tab(cr, 154.4, 140, 201);

        /* the upper body: side panels a shade darker than the raised middle */
        Fill(cr, "#BFC3C8", 17.4, 3, 137.8, 138, 3);
        Fill(cr, "#D6D9DD", 17.4, 1, 137.8, 137, 3);
        Fill(cr, "#C7CACF", 35.2, 0, 103.3, 138, 2.5);
        Vgrad(cr, "#E8EAED", "#DEE1E4", 36.2, 0, 101.3, 137, 2);

        /* the light strip at the top */
        Fill(cr, "#C9CCD0", 80.5, 0, 10.8, 30, 1.5);
        Vgrad(cr, "#F7F8F9", "#E9EBED", 81.5, 0, 8.8, 28.6, 1);

        /* the port marks, embossed: D B on the left, C A on the right */
        string[] pl = { "D", "B" }, pr = { "C", "A" };
        for (int i = 0; i < 2; i++) {
            double y = 18 + i * 52;
            cr.SetLineWidth(0.9);
            Hex(cr, "#CDD0D4");
            cr.NewPath();
            Rrect(cr, 35.7, y, 9.1, 22, 2);
            cr.Stroke();
            cr.NewPath();
            Rrect(cr, 128.7, y, 9.1, 22, 2);
            cr.Stroke();
            cr.NewPath();
            Text(cr, "#C3C7CC", 40.3, y + 15, 8, true, true, pl[i]);
            cr.NewPath();
            Text(cr, "#C3C7CC", 133.2, y + 15, 8, true, true, pr[i]);
            cr.NewPath();
        }

        /* the green button in its white frame */
        Fill(cr, "#D2D5D9", 71.8, 44.4, 29, 29, 4.5);
        Fill(cr, "#F6F7F8", 72.7, 45.3, 27.2, 27.2, 4);
        Fill(cr, "#36A86B", 75.5, 48.1, 21.6, 21.6, 3);
        Vgrad(cr, "#5FD192", "#43BE7D", 76.2, 48.8, 20.2, 20.2, 2.5);

        /* the foot: wider, with a blank square where the logo sits */
        Fill(cr, "#BDC1C6", 17.4, 138, 137.8, 76, 4);
        Vgrad(cr, "#ECEEF0", "#E1E4E7", 17.4, 136, 137.8, 76, 4);
        Fill(cr, "#D0D3D7", 76.3, 155, 20, 20, 1.5);
        Fill(cr, "#E9EBEE", 77.3, 156, 18, 18, 1);

        cr.Restore();
        }

        /* ------------------------------------------------------------ WeDo 2.0 hub */

        public static void DrawWedo(Cr cr, int w, int h) {
        cr.Save();
        BeginN(cr, w, h, 0, 375, -90, 628);

        /* side plates with their four holes */
        Fill(cr, "#9AA0A8", 0, 131, 60, 245, 3);
        Fill(cr, "#9AA0A8", 315, 131, 60, 245, 3);
        for (int i = 0; i < 4; i++) {
            double y = 160 + i * 63.5;
            Dot(cr, "#B9BFC6", 28, y, 18);
            Dot(cr, "#3A3E44", 28, y, 11);
            Dot(cr, "#B9BFC6", 347, y, 18);
            Dot(cr, "#3A3E44", 347, y, 11);
        }

        /* the body, rounded more at the top */
        Fill(cr, "#BDBFC3", 49, 0, 273, 538, 24);
        Fill(cr, "#BDBFC3", 49, 30, 273, 508, 4);
        Vgrad(cr, "#FBFBFC", "#E9EBEE", 52, 1, 267, 530, 18);

        /* the groove around the light window */
        Hex(cr, "#C3C6CB");
        cr.SetLineWidth(5);
        cr.NewPath();
        cr.MoveTo(118, 8);
        cr.LineTo(118, 180);
        cr.CurveTo(118, 192, 124, 196, 136, 196);
        cr.LineTo(242, 196);
        cr.CurveTo(251, 196, 254, 190, 254, 180);
        cr.LineTo(254, 8);
        cr.Stroke();

        /* the light, and the green button below it */
        Fill(cr, "#1E7E92", 146, 1, 82, 172, 4);
        Vgrad(cr, "#A9E4F4", "#46C3E2", 149, 2, 76, 99, 2);
        LedGlow(cr, 185, 71, 40);
        Fill(cr, "#1F7A55", 155, 103, 64, 64, 5);
        Vgrad(cr, "#35B46F", "#279A5E", 159, 107, 56, 56, 4);

        /* studs: the top two rows have only the outer columns */
        double[] sx = { 79, 149, 219, 289 };
        double[] sy = { 95, 164, 235, 303, 371, 440 };
        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 4; c++) {
                if (r < 2 && (c == 1 || c == 2)) continue;
                Dot(cr, "#A2A6AD", sx[c] + 2, sy[r] + 4, 22);
                Dot(cr, "#F6F7F8", sx[c], sy[r], 20);
                Dot(cr, "#E0E2E6", sx[c], sy[r], 15);
                Text(cr, "#B4B8BE", sx[c], sy[r] + 4, 11, true, true, "LEGO");
                cr.NewPath();
            }

        /* speaker holes */
        Dot(cr, "#33363B", 184, 335, 4.5);
        Dot(cr, "#33363B", 184, 403, 4.5);

        /* the two port marks on the bottom edge */
        Hex(cr, "#B4B8BE");
        cr.SetLineWidth(4);
        for (int i = 0; i < 2; i++) {
            double x = 72 + i * 137;
            cr.NewPath();
            cr.MoveTo(x, 536);
            cr.LineTo(x, 500);
            cr.CurveTo(x, 492, x + 4, 488, x + 14, 488);
            cr.LineTo(x + 24, 488);
            cr.MoveTo(x + 61, 488);
            cr.LineTo(x + 71, 488);
            cr.CurveTo(x + 81, 488, x + 85, 492, x + 85, 500);
            cr.LineTo(x + 85, 536);
            cr.MoveTo(x + 29, 501);
            cr.LineTo(x + 37, 488);
            cr.LineTo(x + 45, 501);
            cr.MoveTo(x + 49, 488);
            cr.LineTo(x + 56, 501);
            cr.LineTo(x + 63, 488);
            cr.Stroke();
        }
        cr.Restore();
        }

        /* The Technic Move Hub seen from the face with the button, motor C end down.
         * 384 x 720 design units, x centred on 0. */
        static void MoveArt(Cr cr) {
            /* beam tabs with pin holes, behind the side frames */
            double[][] tab = { new double[] { 28, 46 }, new double[] { 114, 46 }, new double[] { 198, 132 } };
            double[] hole = { 51, 137, 220, 264, 308 };
            for (int side = -1; side <= 1; side += 2) {
                for (int i = 0; i < 3; i++) {
                    Fill(cr, "#8E9298", side * 168 - 24, tab[i][0], 48, tab[i][1], 18);
                    Fill(cr, "#A3A7AC", side * 168 - 22, tab[i][0] + 2, 44, tab[i][1] - 4, 16);
                }
                for (int i = 0; i < 5; i++) {
                    Dot(cr, "#6F737A", side * 172, hole[i], 15);
                    Dot(cr, "#F2F3F5", side * 172, hole[i], 10);
                }
                /* the A or B output: a red axle hub on the side, between two lugs,
                 * and on the end next to it */
                Fill(cr, "#A81F26", side * 162 - 13, 79, 26, 30, 6);
                Fill(cr, "#D93A41", side * 162 - 11, 81, 22, 24, 5);
                Fill(cr, "#A81F26", side * 131 - 13, 17, 26, 20, 6);
                Fill(cr, "#D93A41", side * 131 - 11, 19, 22, 16, 5);

                /* the side frame */
                Fill(cr, "#7C8086", side * 130 - 26, 30, 52, 468, 9);
                Fill(cr, "#9599A0", side * 130 - 24, 30, 48, 464, 8);

                /* the light grey lugs beside the battery cover */
                Fill(cr, "#BDC1C6", side * 124 - 20, 496, 40, 172, 5);
                Fill(cr, "#DADDE0", side * 124 - 18, 496, 36, 169, 4);
                for (int i = 0; i < 2; i++) {
                    Dot(cr, "#A9ADB3", side * 126, 527 + i * 85, 15);
                    Dot(cr, "#F2F3F5", side * 126, 527 + i * 85, 10);
                }
                /* lamp sockets at the two corners of the A B end */
                Fill(cr, "#C9CCD0", side * 95 - 14, 0, 28, 34, 11);
                Fill(cr, "#E9EBEE", side * 95 - 12, 2, 24, 30, 9);
            }

            /* the motor C output */
            Fill(cr, "#A81F26", -17, 700, 34, 20, 6);
            Fill(cr, "#D93A41", -15, 700, 30, 17, 5);
            Fill(cr, "#C9CCD0", -66, 650, 132, 62, 6);
            Fill(cr, "#E1E4E7", -66, 650, 132, 58, 6);

            /* the shell and the battery cover */
            Fill(cr, "#BDC1C6", -112, 9, 224, 397, 10);
            Vgrad(cr, "#EEF0F2", "#E3E6E9", -112, 7, 224, 396, 10);
            Fill(cr, "#BDC1C6", -108, 404, 216, 264, 6);
            Vgrad(cr, "#E8EAED", "#DEE1E4", -108, 406, 216, 258, 6);
            Fill(cr, "#B4B8BE", -108, 402, 216, 4, 0);

            /* the green button in its white frame */
            Fill(cr, "#D2D5D9", -31, 80, 62, 62, 9);
            Fill(cr, "#F6F7F8", -29, 82, 58, 58, 8);
            Fill(cr, "#36A86B", -23, 88, 46, 46, 6);
            Vgrad(cr, "#5FD192", "#43BE7D", -21.5, 89.5, 43, 43, 5);

            /* the motor letters, embossed like the port marks of the other hubs */
            double[] mx = { -80, 80, 0 }, my = { 94, 94, 612 };
            string[] mn = { "A", "B", "C" };
            for (int i = 0; i < 3; i++) {
                cr.NewPath();
                Ring(cr, "#AEB3B9", mx[i], my[i], 19, 3);
                cr.NewPath();
                Text(cr, "#8E949B", mx[i], my[i] + 8, 23, true, true, mn[i]);
                cr.NewPath();
            }

            /* the light strip */
            Fill(cr, "#C9CCD0", -11, 172, 22, 72, 5);
            Vgrad(cr, "#F7F8F9", "#E4E7EA", -8.5, 174.5, 17, 67, 3);
        }

        public static void DrawMove(Cr cr, int w, int h) {
            cr.Save();
            BeginN(cr, w, h, -192, 192, 0, 720);
            MoveArt(cr);
            cr.Restore();
        }

        /* The DUPLO train base (10874) from above, yellow coupling to the right.
         * Centred on 0,0; 8 columns of studs, 40 apart, with 6 in the outer rows. */
        static void DuploArt(Cr cr) {
            double p = 40;

            /* buffers at the four corners and the two couplings, under the body */
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2) {
                    Fill(cr, "#101114", sx * 171 - 11, sy * 58 - 15, 22, 30, 6);
                    Fill(cr, "#2C2F34", sx * 171 - 9, sy * 58 - 13, 18, 26, 5);
                }
            Fill(cr, "#101114", -196, -6, 34, 12, 4);           /* black pin */
            Dot(cr, "#101114", -198, 0, 13);
            Dot(cr, "#33363C", -198, 0, 9);
            Fill(cr, "#D9A800", 160, -10, 30, 20, 4);           /* yellow hook */
            Dot(cr, "#F6C700", 203, 0, 23);
            Dot(cr, "#101114", 205, 0, 10);
            Fill(cr, "#101114", 205, -8, 23, 16, 0);

            Fill(cr, "#0E0F11", -167, -85, 334, 174, 32);
            Fill(cr, "#4A4E55", -166, -86, 332, 170, 31);       /* lit edge */
            Fill(cr, "#24262A", -164, -83, 328, 166, 29);

            /* the two openings, between the 2nd and 3rd column and the 6th and 7th */
            for (int side = -1; side <= 1; side += 2) {
                Fill(cr, "#4A4E55", side * 2 * p - 10, -33, 20, 68, 3);
                Fill(cr, "#08090A", side * 2 * p - 9, -34, 18, 66, 2);
            }

            for (int row = 0; row < 4; row++) {
                int edge = row == 0 || row == 3 ? 1 : 0;                   /* 6 studs, centred */
                for (int col = edge; col < 8 - edge; col++) {
                    double x = (col - 3.5) * p, y = (row - 1.5) * p;
                    Dot(cr, "#0E0F11", x + 0.8, y + 1.8, 12.5);
                    Dot(cr, "#54585F", x, y, 12);
                    Dot(cr, "#2C2F34", x, y + 0.8, 11);
                    Dot(cr, "#141518", x, y, 7);
                    Dot(cr, "#80858D", x - 5, y - 7, 1.8);
                }
            }
            Dot(cr, "#54585F", 0, 0, 7);                        /* middle screw */
            Dot(cr, "#141518", 0, 0, 4);

            Dot(cr, "#0E0F11", 3 * p + 0.8, 1.8, 13);           /* the yellow socket */
            Dot(cr, "#F6C700", 3 * p, 0, 12);
            Dot(cr, "#A67F00", 3 * p, 0, 6);
        }

        public static void DrawDuplo(Cr cr, int w, int h) {
            cr.Save();
            BeginN(cr, w, h, -86, 86, -228, 212);
            cr.Rotate(-Math.PI / 2);                            /* hook at the top */
            DuploArt(cr);
            cr.Restore();
        }

        /* ------------------------------------------------------------ City Hub */

        public static void DrawCity(Cr cr, int w, int h) {
        cr.Save();
        BeginN(cr, w, h, 0, 388, -87, 857);

        Fill(cr, "#BDBFC3", 0, 0, 388, 768, 7);
        Vgrad(cr, "#FBFBFC", "#E9EBEE", 2, 1, 384, 758, 6);

        /* studs: the two rows beside the button have only the outer columns */
        double[] sx = { 49, 145, 243, 339 };
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 4; c++) {
                double y = 48 + r * 96;
                if ((r == 1 || r == 2) && (c == 1 || c == 2)) continue;
                Dot(cr, "#A2A6AD", sx[c] + 2, y + 5, 31);
                Dot(cr, "#F6F7F8", sx[c], y, 29);
                Dot(cr, "#E0E2E6", sx[c], y, 22);
                Text(cr, "#B4B8BE", sx[c], y + 6, 16, true, true, "LEGO");
                cr.NewPath();
            }

        /* the light pipe on the top edge */
        Fill(cr, "#7FBF9E", 176, 0, 36, 94, 3);
        Vgrad(cr, "#E2FCEB", "#B4F0CB", 179, 1, 30, 90, 2);
        LedGlow(cr, 194, 52, 34);

        /* the green button in its white frame */
        Fill(cr, "#C3C6CB", 136, 128, 116, 116, 17);
        Fill(cr, "#F7F8F9", 140, 132, 108, 108, 14);
        Fill(cr, "#1F7A55", 147, 139, 94, 94, 8);
        Vgrad(cr, "#35B46F", "#279A5E", 152, 144, 84, 84, 6);
        cr.Restore();
        }

        /* ------------------------------------------------------------ BOOST Move Hub */

        static void Stud(Cr cr, double cx, double cy, string baseColor) {
            Dot(cr, "#C9CCD0", cx + 0.6, cy + 1.2, 8.4);
            Dot(cr, baseColor, cx, cy, 8.0);
            Ring(cr, "#D9DCDF", cx, cy, 6.2, 1.0);
            Dot(cr, "#FFFFFF", cx - 2.4, cy - 2.6, 2.0);
        }

        public static void DrawBoost(Cr cr, int w, int h) {
            cr.Save();
            BeginN(cr, w, h, 0, 144, 0, 392);
            const double u = 24;

            /* the hub under the plates: full width at the top and the foot,
             * narrower round the middle */
            Fill(cr, "#BFC3C8", 0, 3, 144, 128, 4);
            Vgrad(cr, "#EEF0F2", "#E2E5E8", 0, 0, 144, 128, 4);
            Fill(cr, "#C6C9CE", 12, 128, 120, 120, 2);
            Fill(cr, "#BFC3C8", 0, 250, 144, 142, 4);
            Vgrad(cr, "#EEF0F2", "#E2E5E8", 0, 248, 144, 142, 4);

            /* studs on the outer columns, top block and foot */
            for (int r = 0; r < 5; r++) {
                Stud(cr, 12, 14 + r * u, "#F0F2F4");
                Stud(cr, 132, 14 + r * u, "#F0F2F4");
            }
            for (int r = 0; r < 5; r++) {
                Stud(cr, 12, 272 + r * u, "#F0F2F4");
                Stud(cr, 132, 272 + r * u, "#F0F2F4");
            }

            /* the raised plate down the middle, four studs wide */
            Fill(cr, "#C3C6CB", 24, 2, 96, 390, 3);
            Vgrad(cr, "#FAFBFC", "#F0F2F4", 24, 0, 96, 388, 3);
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    Stud(cr, 36 + c * u, 14 + r * u, "#F8F9FA");
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 4; c++)
                    Stud(cr, 36 + c * u, 198 + r * u, "#F8F9FA");

            /* the panel with the green button and the light slit */
            Fill(cr, "#DADDE0", 30, 100, 84, 88, 3);
            Fill(cr, "#F4F5F7", 31, 101, 82, 86, 2.5);
            Fill(cr, "#2E9C62", 58, 112, 28, 28, 3);
            Vgrad(cr, "#5FCB8E", "#3FB676", 59, 113, 26, 26, 2.6);
            Fill(cr, "#C9CCD0", 67.5, 152, 9, 28, 1.5);
            Vgrad(cr, "#FFFFFF", "#ECEEF0", 68.5, 153, 7, 26, 1);

            cr.Restore();
        }

        /* ------------------------------------------------------------------ Spybot */

        public static void DrawSpybot(Cr cr, int w, int h) {
            cr.Save();
            /* Seen from above, from a photograph of the real one, with its clear
             * plastic in blue. The coordinates are the photograph's; x = 535 is the
             * middle, and whatever comes in pairs is mirrored about it. */
            BeginN(cr, w, h, 265, 805, 42, 1055);
            cr.SetJoinRound();

            /* the two fins at the back, clear blue with studs along them */
            double[] fin = { 322,45, 412,45, 412,125, 360,150, 330,200, 316,300,
                                   315,442, 283,405, 280,248, 268,230, 268,135 };
            double[] lip = { 334,62, 396,62, 396,112, 345,140, 312,196, 300,300,
                                   299,402, 294,394, 292,240, 282,224, 282,142 };
            for (int side = 0; side < 2; side++) {
                double[] a = new double[22], b = new double[22];
                for (int i = 0; i < 22; i++) {
                    a[i] = side == 1 && i % 2 == 0 ? 1070 - fin[i] : fin[i];
                    b[i] = side == 1 && i % 2 == 0 ? 1070 - lip[i] : lip[i];
                }
                Path(cr, a, 11); Hex(cr, "#0A3577"); cr.Fill();
                Path(cr, b, 11); Hex(cr, "#1C68C9"); cr.Fill();
                double x = side == 1 ? 1070 - 302 : 302;
                Dot(cr, "#062556", side == 1 ? 743 : 327, 108, 19);
                for (int i = 0; i < 3; i++) {
                    Dot(cr, "#08326F", x, 218 + i * 68, 23);
                    Dot(cr, "#3C93EC", x, 216 + i * 68, 16);
                    Dot(cr, "#A9D6FF", x - 5, 210 + i * 68, 5);
                }
            }

            /* the grey body under the front half */
            double[] body = { 318,440, 302,455, 288,520, 283,640, 265,735,
                                    265,865, 290,950, 340,998, 730,998, 780,950,
                                    805,865, 805,735, 787,640, 782,520, 768,455,
                                    752,440 };
            double[] deck = { 326,446, 312,462, 299,524, 294,642, 276,738,
                                    276,860, 299,942, 346,985, 724,985, 771,942,
                                    794,860, 794,738, 776,642, 771,524, 758,462,
                                    744,446 };
            Path(cr, body, 16); Hex(cr, "#868988"); cr.Fill();
            Path(cr, deck, 16); Hex(cr, "#B4B7B6"); cr.Fill();
            for (int side = 0; side < 2; side++) {
                double x = side == 1 ? 772 : 298;
                for (int i = 0; i < 2; i++) {
                    Dot(cr, "#828584", x, 773 + i * 64, 24);
                    Dot(cr, "#D6D8D7", x, 773 + i * 64, 17);
                    Dot(cr, "#A3A6A5", x, 773 + i * 64, 8);
                }
            }

            /* the small white knob that peeps out behind the canopy */
            Dot(cr, "#DADBD9", 535, 108, 24);

            /* the long clear canopy, the circuit board showing through */
            cr.Save();
            cr.NewPath();
            cr.MoveTo(388, 112);
            cr.CurveTo(440, 100, 630, 100, 682, 112);
            cr.CurveTo(718, 122, 728, 200, 735, 310);
            cr.CurveTo(746, 420, 748, 540, 742, 660);
            cr.LineTo(328, 660);
            cr.CurveTo(322, 540, 324, 420, 335, 310);
            cr.CurveTo(342, 200, 352, 122, 388, 112);
            cr.ClosePath();
            cr.Clip();
            Vgrad(cr, "#2179DC", "#0B4398", 318, 100, 436, 565, 0);

            Fill(cr, "#11749C", 368, 196, 334, 366, 18);       /* the board */
            Fill(cr, "#0F668C", 400, 530, 270, 80, 10);
            for (int i = 0; i < 6; i++) {                         /* its tracks */
                Fill(cr, "#2F9CC4", 385 + i * 9, 390, 4, 150, 0);
                Fill(cr, "#2F9CC4", 640 + i * 9, 420, 4, 120, 0);
            }
            Fill(cr, "#072547", 618, 362, 70, 70, 6);          /* chips */
            Fill(cr, "#072547", 392, 262, 46, 72, 5);
            Fill(cr, "#072547", 566, 392, 34, 44, 4);
            for (int i = 0; i < 5; i++) {
                Fill(cr, "#BFE3F5", 606, 368 + i * 13, 12, 6, 0);
                Fill(cr, "#BFE3F5", 688, 368 + i * 13, 12, 6, 0);
            }
            for (int i = 0; i < 4; i++) {                         /* small parts */
                Fill(cr, "#CDE9F8", 450 + i * 34, 224, 20, 12, 2);
                Fill(cr, "#CDE9F8", 456 + i * 30, 290, 12, 24, 2);
                Fill(cr, "#E6C16A", 612 + i * 20, 470, 10, 22, 2);
            }
            Fill(cr, "#9CC3DC", 505, 372, 36, 102, 18);        /* the crystal */
            Fill(cr, "#D4ECFA", 512, 384, 9, 76, 4);
            Fill(cr, "#061A33", 462, 488, 140, 52, 16);        /* the capacitor */
            Fill(cr, "#8FB9D6", 484, 497, 28, 12, 3);
            Fill(cr, "#8FB9D6", 552, 497, 28, 12, 3);

            /* the two bright bands where the light catches the plastic */
            double[,] band = { { 364, 254, 334 }, { 380, 342, 302 } };
            for (int i = 0; i < 2; i++) {
                cr.SetSourceRgba(0.45, 0.78, 1, 0.45);
                Rrect(cr, band[i, 0] - 8, band[i, 1] - 16, band[i, 2] + 16, 32, 16);
                cr.Fill();
                cr.SetSourceRgba(0.88, 0.96, 1, 0.92);
                Rrect(cr, band[i, 0], band[i, 1] - 6, band[i, 2], 12, 6);
                cr.Fill();
            }
            cr.SetSourceRgba(1, 1, 1, 0.20);
            Rrect(cr, 346, 180, 34, 380, 17);
            cr.Fill();
            cr.Restore();

            /* the edge of the canopy */
            cr.NewPath();
            cr.MoveTo(388, 112);
            cr.CurveTo(440, 100, 630, 100, 682, 112);
            cr.CurveTo(718, 122, 728, 200, 735, 310);
            cr.CurveTo(746, 420, 748, 540, 742, 660);
            cr.LineTo(328, 660);
            cr.CurveTo(322, 540, 324, 420, 335, 310);
            cr.CurveTo(342, 200, 352, 122, 388, 112);
            cr.ClosePath();
            Hex(cr, "#0A3577");
            cr.SetLineWidth(9);
            cr.Stroke();

            /* the grey plate that carries the lights, the sensor and the buttons */
            for (int pass = 0; pass < 2; pass++) {
                cr.NewPath();
                cr.MoveTo(320, 662);
                cr.CurveTo(400, 600, 470, 570, 535, 570);
                cr.CurveTo(600, 570, 670, 600, 750, 662);
                cr.LineTo(742, 708);
                cr.LineTo(650, 722);
                cr.LineTo(602, 784);
                cr.LineTo(602, 905);
                cr.LineTo(578, 952);
                cr.LineTo(492, 952);
                cr.LineTo(468, 905);
                cr.LineTo(468, 784);
                cr.LineTo(420, 722);
                cr.LineTo(328, 708);
                cr.ClosePath();
                Hex(cr, pass == 1 ? "#8E9190" : "#CDD0CF");
                if (pass == 1) { cr.SetLineWidth(6); cr.Stroke(); }
                else cr.Fill();
            }

            /* the six lights in an arc, one of them on */
            double[,] led = { {422, 674}, {456, 632}, {506, 608},
                                       {564, 608}, {614, 632}, {648, 674} };
            for (int i = 0; i < 6; i++) {
                Dot(cr, "#777A79", led[i, 0], led[i, 1], 20);
                Dot(cr, i == 3 ? "#6BE33C" : "#152238", led[i, 0], led[i, 1], 14);
                Dot(cr, i == 3 ? "#E9FFD8" : "#8FA6C4", led[i, 0] - 4, led[i, 1] - 4, 4);
            }

            /* the light sensor in its pointed plate */
            double[] eye = { 486,686, 584,686, 592,704, 552,754, 518,754, 478,704 };
            Path(cr, eye, 6); Hex(cr, "#E0E2E1"); cr.Fill();
            Path(cr, eye, 6); Hex(cr, "#8E9190");
            cr.SetLineWidth(5); cr.Stroke();
            Dot(cr, "#5F6261", 535, 716, 21);
            Dot(cr, "#14161A", 535, 716, 15);
            Dot(cr, "#FFFFFF", 530, 711, 4);

            /* the black button and the white one with its arrow */
            Fill(cr, "#6F7271", 508, 796, 54, 52, 8);
            Fill(cr, "#1B1D20", 512, 800, 46, 44, 6);
            Fill(cr, "#34373C", 522, 810, 26, 24, 5);
            Fill(cr, "#8E9190", 508, 862, 54, 56, 8);
            Fill(cr, "#F1F2F0", 512, 866, 46, 48, 6);
            double[] play = { 525,877, 549,890, 525,903 };
            Path(cr, play, 3); Hex(cr, "#868988"); cr.Fill();

            /* the clear blue nose, with its four studs */
            for (int pass = 0; pass < 2; pass++) {
                cr.Save();
                cr.NewPath();
                cr.MoveTo(335, 905);
                cr.LineTo(386, 905);
                cr.LineTo(386, 868);
                cr.CurveTo(386, 850, 398, 842, 415, 842);
                cr.LineTo(460, 842);
                cr.LineTo(468, 905);
                cr.LineTo(494, 952);
                cr.LineTo(576, 952);
                cr.LineTo(602, 905);
                cr.LineTo(610, 842);
                cr.LineTo(655, 842);
                cr.CurveTo(672, 842, 684, 850, 684, 868);
                cr.LineTo(684, 905);
                cr.LineTo(735, 905);
                cr.LineTo(730, 992);
                cr.CurveTo(708, 1045, 665, 1055, 610, 1055);
                cr.LineTo(460, 1055);
                cr.CurveTo(405, 1055, 362, 1045, 340, 992);
                cr.ClosePath();
                if (pass == 1) {
                    Hex(cr, "#0A3577");
                    cr.SetLineWidth(8);
                    cr.Stroke();
                } else {
                    cr.Clip();
                    Vgrad(cr, "#2580E0", "#0C4AA2", 330, 842, 410, 213, 0);
                    cr.SetSourceRgba(0.80, 0.93, 1, 0.55);
                    Rrect(cr, 392, 1010, 286, 10, 5);
                    cr.Fill();
                }
                cr.Restore();
            }
            double[,] stud = { {423, 875}, {423, 942}, {647, 875}, {647, 942} };
            for (int i = 0; i < 4; i++) {
                Dot(cr, "#08326F", stud[i, 0], stud[i, 1] + 2, 24);
                Dot(cr, "#3C93EC", stud[i, 0], stud[i, 1], 17);
                Dot(cr, "#A9D6FF", stud[i, 0] - 5, stud[i, 1] - 6, 5);
            }

            cr.Restore();
        }

        /// The outline of n x,y pairs, closed, to be filled or stroked.
        static void Path(Cr cr, double[] pt, int n)
        {
            cr.NewPath();
            cr.MoveTo(pt[0], pt[1]);
            for (int i = 1; i < n; i++) cr.LineTo(pt[i * 2], pt[i * 2 + 1]);
            cr.ClosePath();
        }

        /* ------------------------------------------------------ SPIKE Essential hub */

        public static void DrawEssential(Cr cr, int w, int h) {
            cr.Save();
            /* The same design box as the SPIKE Prime hub, so the two cards compare as
             * the hubs do: this one is about two thirds of its height. */
            BeginN(cr, w, h, 5, 179, 0, 257);

            /* the white face */
            Fill(cr, "#BDBFC3", 35, 47, 114, 164, 9);
            cr.Save();
            Rrect(cr, 35, 44, 114, 164, 9);
            cr.Clip();
            Vgrad(cr, "#FBFBFC", "#EEEFF1", 35, 44, 114, 164, 0);
            cr.Restore();

            /* the holes in the four corners */
            double[,] hole = { {48, 57}, {136, 57}, {48, 195}, {136, 195} };
            for (int i = 0; i < 4; i++) {
                Dot(cr, "#D3D5D9", hole[i, 0], hole[i, 1], 6.6);
                Dot(cr, "#B4B7BC", hole[i, 0], hole[i, 1], 4.6);
                Dot(cr, "#E7E8EA", hole[i, 0] + 0.6, hole[i, 1] + 0.8, 3.4);
            }

            /* ports A and B open on the left edge: a notch in the lid, its letter,
             * and a little window in the middle of the inner side */
            double[] port_y = { 84, 168 };
            cr.Save();
            Rrect(cr, 35, 44, 114, 164, 9);
            cr.Clip();
            for (int i = 0; i < 2; i++) {
                double y = port_y[i];
                Fill(cr, "#AEB2B8", 28, y - 18, 31, 36, 7);
                Fill(cr, "#FDFDFE", 28, y - 16, 29, 32, 5.5);
                Fill(cr, "#AEB2B8", 28, y - 13, 26, 26, 4);
                Fill(cr, "#E9EAED", 28, y - 11, 24, 22, 2.5);
                Text(cr, "#6F757E", 43, y + 5.5, 16, true, true, i == 0 ? "A" : "B");
                Fill(cr, "#AEB2B8", 51, y - 6, 10, 12, 2);
                Fill(cr, "#DCE6F2", 52.5, y - 4.5, 7, 9, 1);
            }
            cr.Restore();

            /* the square button, right of centre, with its light beside it */
            Fill(cr, "#C3C6CB", 97, 112, 28, 28, 4);
            Fill(cr, "#F7F8F9", 98.8, 113.8, 24.4, 24.4, 3);
            Fill(cr, "#C9CCD1", 127, 122, 14, 8, 2);
            Fill(cr, "#FFFFFF", 128.5, 123.5, 11, 5, 1.5);

            cr.Restore();
        }
    }
}
