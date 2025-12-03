// BSD 3-Clause License
// Copyright (c) 2025, PhD Gabriele Morra
// All rights reserved.
//
// Redistribution and use are permitted under specific conditions. See LICENSE.txt for details.


using System.Collections.Generic;
using System.IO;

namespace PISTA
{
    public class VarGlobal
    {
        public static double[,] CL_alpha_array = Utilities.ReadTable(Properties.Resources.CL_alpha);
        public static double[,] KTAS_T_array = Utilities.ReadTable(Properties.Resources.KTAS_T);
        public static double[,] KTAS_mubraking_array = Utilities.ReadTable(Properties.Resources.KTAS_mubreaking);
        public static double[,] revT_array = Utilities.ReadTable(Properties.Resources.revT_failure);
        public static double[] alpha_cruise;
        public static double[] CL_cruise;
        public static double[] alpha_takeoff;
        public static double[] CL_takeoff;
        public static double[] alpha_landing;
        public static double[] CL_landing;
        public static double[] KTAS;
        public static double[] thrust;
        public static double CL_max_cruise;
        public static double CL_max_landing;
        public static double CL_max_takeoff;
        public static double b_ground = 0;
        public static double h_ground = 0;
        public static double TOFL_required;
        public static double rho;
        public static int counter;
        public static int idx_max_CL_cruise, idx_max_CL_takeoff, idx_max_CL_landing;
        public static double[] KTAS_mubraking = new double[9];
        public static double[] mu_braking = new double[9];
        public static double[] kTAS_revT = new double[9];
        public static double[] revT = new double[9];
        public static string csvFilePath1 = Path.Combine(Path.GetTempPath(), "KTAS_T.csv");
        public static string csvFilePath2 = Path.Combine(Path.GetTempPath(), "CL_alpha.csv");
        public static bool input_data = false;

        public static double[] KTAS_revT { get => kTAS_revT; set => kTAS_revT = value; }
    }
}
