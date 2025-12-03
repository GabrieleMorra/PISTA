// BSD 3-Clause License
// Copyright (c) 2025, PhD Gabriele Morra
// All rights reserved.
//
// Redistribution and use are permitted under specific conditions. See LICENSE.txt for details.


using System.Collections.Generic;
using System.Windows.Forms;


namespace PISTA
{
    public struct AnalysisData
    {
        public static double TimeStep { get; set; }
        public static double S { get; set; }
        public static double M { get; set; }
        public static double AR { get; set; }
        public static double MuRolling { get; set; }
        public static double RotationSpeed { get; set; }
        public static double AlphaWing { get; set; }
        public static double ClMaxCalib { get; set; }
        public static double VlofVs { get; set; }
        public static double T0 { get; set; }
        public static int    NEngines { get; set; }
        public static double H0 { get; set; }
        public static double DeltaISA { get; set; }
        public static double BGround { get; set; }
        public static double HGround { get; set; }
        public static bool NeedDeckUpdate { get; set; }
        public static bool IsGroundEffectActive { get; set; }

        // Landing parameters
        public static double VappVs { get; set; }
        public static double GammaApp { get; set; }
        public static double StartingHeight { get; set; }
        public static double FlareHeight { get; set; }
        public static double OmegaFlare { get; set; }
        public static double OmegaTD {  get; set; }
        public static bool ThrustReverseActive { get; set; }

    }

    public struct BrakingData
    {
        public static double ReactionTime { get; set; }
        public static double BrakeDelay { get; set; }
        public static double CDincrement { get; set; }
        public static double KLiftDumpersOEI { get; set; }
        public static double ThrustIncrementOEI { get; set; }
        public static int MuInputMethod { get; set; }
        public static double MuBraking { get; set; }
        public static double NTOtoGID { get; set; }
        public static double DelayOfSpoilers { get; set; }
        public static double TimeToFullPressure { get; set; } 
        public static double NTOtoFailed { get; set; }
        public static double PercentWeight { get; set; }
    }

    public struct Aero
    {
        public static double CD0 { get; set; }
        public static double Oswald { get; set; }
        public static double CLalpha { get; set; }
        public static double CLmax { get; set; }
        public static double AlphaStar { get; set; }
        public static double AlphaStall { get; set; }
        public static bool CustomAero { get; set; }
        public static double CDLandingGear { get; set; }
        public static double[] CLArray { get; set; }
        public static double[] AlphaArray { get; set; }
    }


    public struct Engine
    {
        public static double[] T_T0_T0N { get; set; }
        public static double[] T_T0_GID { get; set; }
        public static double[] T_T0_MXR { get; set; }
        public static double T0_SingleEngine { get; set; }
        public static int NumberOfEngines { get; set; }
        public static bool CustomDeck { get; set; }
        public static bool CustomFirstLoad { get; set; } = true;
        public static double CustomMachValue1_TO { get; set; }
        public static double CustomMachValue2_TO { get; set; }
        public static double CustomThrustValue0_TO { get; set; }
        public static double CustomThrustValue1_TO { get; set; }
        public static double CustomThrustValue2_TO { get; set; }
        public static double CustomHeight_TO { get; set; }
        public static string umHeight_TO { get; set; }
        public static double CustomDISA_TO { get; set; }
        public static double CustomMachValue1_IDLE { get; set; }
        public static double CustomMachValue2_IDLE { get; set; }
        public static double CustomThrustValue0_IDLE { get; set; }
        public static double CustomThrustValue1_IDLE { get; set; }
        public static double CustomThrustValue2_IDLE { get; set; }
        public static double CustomHeight_IDLE { get; set; }
        public static string umHeight_IDLE { get; set; }
        public static double CustomDISA_IDLE { get; set; }
        public static double CustomMachValue1_REV { get; set; }
        public static double CustomMachValue2_REV { get; set; }
        public static double CustomThrustValue0_REV { get; set; }
        public static double CustomThrustValue1_REV { get; set; }
        public static double CustomThrustValue2_REV { get; set; }
        public static double CustomHeight_REV { get; set; }
        public static string umHeight_REV { get; set; }
        public static double CustomDISA_REV { get; set; }
        public static double ThrustISASL { get; set; }
        

    }

    public struct TimeHistory
    {
        public struct AccelerationStopPerformance
        {
            public static List<double> Time = new List<double>();
            public static List<double> DistanceX = new List<double>();
            public static List<double> SpeedX = new List<double>();
            public static List<double> AccelerationX = new List<double>();
            public static List<double> Thrust = new List<double>();
            public static List<double> Brake = new List<double>();
            public static List<double> Lift = new List<double>();
            public static List<double> Drag = new List<double>();
            public static List<double> CL = new List<double>();
            public static List<double> CD = new List<double>();
            public static List<double> Efficiency = new List<double>();
        }
        public struct AccelerationGoPerformance
        {
            public static List<double> Time = new List<double>();
            public static List<double> DistanceX = new List<double>();
            public static List<double> SpeedX = new List<double>();
            public static List<double> AccelerationX = new List<double>();
            public static List<double> Thrust = new List<double>();
            public static List<double> Lift = new List<double>();
            public static List<double> Drag = new List<double>();
            public static List<double> CL = new List<double>();
            public static List<double> CD = new List<double>();
            public static List<double> Efficiency = new List<double>();
        }

        public struct AirbornePerformance
        {
            public static List<double> Time = new List<double>();
            public static List<double> DistanceX = new List<double>();
            public static List<double> DistanceY = new List<double>();
            public static List<double> SpeedX = new List<double>();
            public static List<double> SpeedY = new List<double>();
            public static List<double> Thrust = new List<double>();
            public static List<double> Lift = new List<double >();
            public static List<double> RampAngle = new List<double>();
            public static List<double> Alpha = new List<double>();
            public static List<double> Theta = new List<double>();
            public static List<double> Drag = new List<double>();
            public static List<double> CL = new List<double>();
            public static List<double> CD = new List<double>();
            public static List<double> Efficiency = new List<double>();
            public static List<double> Gradient = new List<double>();
        }
    }
}
