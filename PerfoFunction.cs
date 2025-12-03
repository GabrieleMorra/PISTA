// BSD 3-Clause License
// Copyright (c) 2025, PhD Gabriele Morra
// All rights reserved.
//
// Redistribution and use are permitted under specific conditions. See LICENSE.txt for details.


using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Windows.Forms;
using MathNet.Numerics.RootFinding;

namespace PISTA
{
    public class PerfoFunction
    {
        public static Form_TO FormTakeOff;

        public static bool IsTakeOffFeasible(double Ttot)
        {
            double Kes, CL, L, CD, D, Dfriction, T;
            double S = AnalysisData.S;
            double M = AnalysisData.M;
            double CD0 = Aero.CD0;
            double Oswald = Aero.Oswald;
            double AR = AnalysisData.AR;
            double Vs = PerfoFunction.CalculateVs("takeoff");
            double VlofVs = AnalysisData.VlofVs;
            double Vlof = VlofVs * Vs;
            double q = 0.5 * VarGlobal.rho * Math.Pow(Vlof, 2);
            double alpha = AnalysisData.AlphaWing;

            if (AnalysisData.BGround == 0 || AnalysisData.HGround == 0 || !AnalysisData.IsGroundEffectActive) Kes = 1;
            else Kes = Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2) / (1 + Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2));

            CL = MathMethods.Interp1(Aero.AlphaArray, Aero.CLArray, alpha);
            L = CL * q * S;

            CD = CD0 + Math.Pow(CL, 2) / (Math.PI * Oswald * AR) * Kes + BrakingData.CDincrement;
            D = CD * q * S;

            Dfriction = AnalysisData.MuRolling * (M * 9.81 - L);

            T = Ttot * Form_Engine.Get_T_T0_T0N(Vlof * 1.944);

            double Fx = T - D - Dfriction;

            if (Fx <= 0)
            {
                MessageBox.Show("Installed thrust is too low. Takeoff is not possibile.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else
            {
                return true;
            }
        }
        public static bool IsLandingFeasible(double Ttot, double AlphaApp)
        {
            double Kes, CL, L, CD, D, T;
            double S = AnalysisData.S;
            double M = AnalysisData.M;
            double CD0 = Aero.CD0;
            double Oswald = Aero.Oswald;
            double AR = AnalysisData.AR;
            double Vs = PerfoFunction.CalculateVs("landing");
            double VappVs = AnalysisData.VappVs;
            double Vapp = VappVs * Vs;
            double q = 0.5 * VarGlobal.rho * Math.Pow(Vapp, 2);
            double alpha = AnalysisData.AlphaWing;

            if (AnalysisData.BGround == 0 || AnalysisData.HGround == 0 || !AnalysisData.IsGroundEffectActive) Kes = 1;
            else Kes = Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2) / (1 + Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2));

            CL = MathMethods.Interp1(Aero.AlphaArray, Aero.CLArray, AlphaApp+alpha);
            L = CL * q * S;

            CD = CD0 + Math.Pow(CL, 2) / (Math.PI * Oswald * AR) * Kes;
            D = CD * q * S;

            // TO DO: metti Get_T_T0
            T = Ttot * Form_Engine.Get_T_T0_T0N(Vapp * 1.944);

            double Fx = T - D;

            if (Fx <= 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public static double CalculateVs(string case_scenario)
        {
            double Vs = 0;
            double M = AnalysisData.M;
            double S = AnalysisData.S;

            switch (case_scenario)
            {
                case "takeoff":
                    Vs = Math.Sqrt(2 * M * 9.81 / (VarGlobal.rho * S * Aero.CLmax));
                    break;
                case "landing":
                    Vs = Math.Sqrt(2 * M * 9.81 / (VarGlobal.rho * S * Aero.CLmax));
                    break;
                case "cruise":
                    Vs = Math.Sqrt(2 * M * 9.81 / (VarGlobal.rho * S * VarGlobal.CL_max_cruise));
                    break;
            }
            return Vs;
        }
        public static (double sx, double Vx, double ax, double L, double D, double CL, double CD) CalculateVx(double alpha, double V0, double s0, double T0, double TimeStep, bool IsEngineFailed)
        {
            double CL, D, CD, T, Fx, L, ax, Vx, sx, Kes, Dfriction;

            double S = AnalysisData.S;
            double M = AnalysisData.M;
            double CD0 = Aero.CD0;
            double Oswald = Aero.Oswald;
            double AR = AnalysisData.AR;
            double q = 0.5 * VarGlobal.rho * Math.Pow(V0, 2);

            if (AnalysisData.BGround == 0 || AnalysisData.HGround == 0 || !AnalysisData.IsGroundEffectActive) Kes = 1;
            else Kes = Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2) / (1 + Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2));

            CL = MathMethods.Interp1(Aero.AlphaArray, Aero.CLArray, alpha);
            L = CL * q * S;

            double CDIncerment = IsEngineFailed ? BrakingData.CDincrement : 0.0;

            CD = CD0 + Math.Pow(CL, 2) / (Math.PI * Oswald * AR) * Kes + CDIncerment;
            D = CD * q * S;

            Dfriction = AnalysisData.MuRolling * (M * 9.81 - L);

            T = T0 * Form_Engine.Get_T_T0_T0N(V0 * 1.944);

            Fx = T - D - Dfriction;
            ax = Fx / M;

            // Euler integration (correct for constant acceleration in small time step)
            Vx = V0 + ax * TimeStep;
            sx = s0 + V0 * TimeStep + 0.5 * ax * Math.Pow(TimeStep, 2);

            return (sx, Vx, ax, L, D, CL, CD);
        }
        public static (double sx, double Vx, double ax, double L, double D, double CL, double CD) CalculateVxBraking(double Alpha, double V0, double s0, double BrakingForce, double TimeStep)
        {
            double CL, D, CD, Fx, L, ax, Vx, sx, Kes, Dfriction;

            double S = AnalysisData.S;
            double M = AnalysisData.M;
            double CD0 = Aero.CD0;
            double Oswald = Aero.Oswald;
            double AR = AnalysisData.AR;
            double q = 0.5 * VarGlobal.rho * Math.Pow(V0, 2);

            if (AnalysisData.BGround == 0 || AnalysisData.HGround == 0 || !AnalysisData.IsGroundEffectActive) Kes = 1;
            else Kes = Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2) / (1 + Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2));

            CL = MathMethods.Interp1(Aero.AlphaArray, Aero.CLArray, Alpha);
            L = CL * q * S;

            CD = CD0 + Math.Pow(CL, 2) / (Math.PI * Oswald * AR) * Kes + BrakingData.CDincrement;
            D = CD * q * S;

            Dfriction = AnalysisData.MuRolling * (M * 9.81 - L);

            Fx = -(BrakingForce + D + Dfriction);
            ax = Fx / M;

            // Euler integration (correct for constant acceleration in small time step)
            Vx = V0 + ax * TimeStep;
            sx = s0 + V0 * TimeStep + 0.5 * ax * Math.Pow(TimeStep, 2);

            return (sx, Vx, ax, L, D, CL, CD);
        }
        public static double CalculateVr(double Ttot)
        {
            double VlofVs = AnalysisData.VlofVs;
            double M = AnalysisData.M;
            double S = AnalysisData.S;
            double AlphaWing = AnalysisData.AlphaWing;

            double CLEndRotation = (1 / Math.Pow(VlofVs, 2)) * Aero.CLmax;
            double AlphaEndRotation = MathMethods.Interp1(Aero.CLArray, Aero.AlphaArray, CLEndRotation);
            double Vs = PerfoFunction.CalculateVs("takeoff");
            double Vlof = VlofVs * Vs;

            double Alpha;
            double RotationSpeed = AnalysisData.RotationSpeed; // [deg/s]
            double Vx, Sx, S0, V0, Vr;
            double TimeStep = AnalysisData.TimeStep;

            Func<double, double> VrFind = Vrot =>
            {
                Vx = 0; Sx = 0; S0 = 0; V0 = 0;
                Alpha = AlphaWing;
                int iter = 0;

                // Ground roll phase, no rotation
                while (Vx <= Vrot)
                {
                    (Sx, Vx, _, _, _, _, _) = PerfoFunction.CalculateVx(Alpha, V0, S0, Ttot, TimeStep, false);
                    V0 = Vx;
                    S0 = Sx;
                    iter++;
                    if (iter == 5000)
                    {
                        return -100.0;
                    }
                    
                }

                // Rotation phase ends when Alpha = AlphaEndRotation
                while (Alpha < AlphaEndRotation)
                {
                    Alpha += RotationSpeed * TimeStep;

                    (Sx, Vx, _, _, _, _, _) = PerfoFunction.CalculateVx(Alpha, V0, S0, Ttot, TimeStep, false);
                    V0 = Vx;
                    S0 = Sx;
                }
                return Vlof - Vx;
            };

            Vr = Brent.FindRoot(VrFind, 0.6 * Vs, 1.6*Vs,1E-1);

            return Vr;
        }
        public static (double sx, double Vx, double alpha, double Vt) CalculateAEO(double AlphaStart, double T0, double TimeStep)
        {
            double VlofVs = AnalysisData.VlofVs;
            double M = AnalysisData.M;
            double CLEndRotation = (1 / Math.Pow(VlofVs, 2)) * Aero.CLmax;
            double AlphaEndRotation = MathMethods.Interp1(Aero.CLArray, Aero.AlphaArray, CLEndRotation);

            double L, D, CL, CD, ax;
            double Alpha = AlphaStart;
            double RotationSpeed = AnalysisData.RotationSpeed; // [deg/s]
            double TotalTime = 0;
            double Vx = 0, sx = 0, s0 = 0, V0 = 0;

            double Vrot = PerfoFunction.CalculateVr(T0);

            while (Vx <= Vrot)
            {
                (sx, Vx, ax, L, D, CL, CD) = PerfoFunction.CalculateVx(Alpha, V0, s0, T0, TimeStep, false);
                V0 = Vx;
                s0 = sx;
                double T = T0 * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
                TotalTime += TimeStep;
                Utilities.AddAccelerationGoPerformance(TotalTime, sx, Vx, ax, T, L, D, CL, CD);
            }

            L = 0;

            // Rotation phase ends when Alpha = AlphaEndRotation
            while (L <= M * 9.81)
            {
                Alpha += RotationSpeed * TimeStep;
                Alpha = (Alpha > AlphaEndRotation) ? AlphaEndRotation : Alpha;
                (sx, Vx, ax, L, D, CL, CD) = PerfoFunction.CalculateVx(Alpha, V0, s0, T0, TimeStep, false);
                V0 = Vx;
                s0 = sx;
                double T = T0 * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
                TotalTime += TimeStep;
                Utilities.AddAccelerationGoPerformance(TotalTime, sx, Vx, ax, T, L, D, CL, CD);
            }



            return (sx, Vx, Alpha, Vrot);
        }
        public static (double sx, double ax) CalculateDecolloOEI(double Vr, double Vf, double Alpha, double TotalThrust, double TimeStep)
        {
            int NEngines = Engine.NumberOfEngines;
            double Vx = 0, sx = 0, V0 = 0, s0 = 0, L = 0, D, CL, CD, T, ax;
            double ThrustOEI = (100 + BrakingData.ThrustIncrementOEI) / 100 * (NEngines - 1) * TotalThrust / NEngines;
            var M = AnalysisData.M;
            double TimeFromFailure = 0;
            double TotalTime = 0;

            (sx, Vx, ax, L, D, CL, CD) = PerfoFunction.CalculateVx(Alpha, V0, s0, TotalThrust, 0.0, false);
            T = TotalThrust * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
            Utilities.AddAccelerationGoPerformance(TotalTime, sx, Vx, ax, T, L, D, CL, CD);

            // Prima rotazione
            while (Vx <= Vr)
            {
                if (Vx < Vf)
                {
                    // Prima failure
                    (sx, Vx, ax, L, D, CL, CD) = CalculateVx(Alpha, V0, s0, TotalThrust, TimeStep, false);
                    V0 = Vx;
                    s0 = sx;
                    TotalTime += TimeStep;
                    T = TotalThrust * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
                    Utilities.AddAccelerationGoPerformance(TotalTime, sx, Vx, ax, T, L, D, CL, CD);
                }
                else
                {
                    TimeFromFailure += TimeStep;
                    double ThrustEngineTurningOff = TotalThrust - (TotalThrust - ThrustOEI) * TimeFromFailure / BrakingData.NTOtoFailed;
                    ThrustEngineTurningOff = Math.Max(ThrustEngineTurningOff, ThrustOEI);

                    // Dopo failure
                    (sx, Vx, ax, L, D, CL, CD) = CalculateVx(Alpha, V0, s0, ThrustEngineTurningOff, TimeStep, true);
                    V0 = Vx;
                    s0 = sx;
                    TotalTime += TimeStep;
                    T = ThrustEngineTurningOff * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
                    Utilities.AddAccelerationGoPerformance(TotalTime, sx, Vx, ax, T, L, D, CL, CD);
                }
            }

            double RotationSpeed = AnalysisData.RotationSpeed; // [deg/s]

            // Rotation phase
            while (L <= M * 9.81)
            {
                Alpha += RotationSpeed * TimeStep;
                if (Alpha >= Aero.AlphaStall)
                {
                    Alpha = Aero.AlphaStall;
                }

                if (Vx < Vf)
                {
                    // Prima failure
                    (sx, Vx, ax, L, D, CL, CD) = CalculateVx(Alpha, V0, s0, TotalThrust, TimeStep, false);
                    TotalTime += TimeStep;
                    T = TotalThrust * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
                    Utilities.AddAccelerationGoPerformance(TotalTime, sx, Vx, ax, T, L, D, CL, CD);
                }
                else
                {
                    // Dopo failure
                    TimeFromFailure += TimeStep;
                    double ThrustEngineTurningOff = TotalThrust - (TotalThrust - ThrustOEI) * TimeFromFailure / BrakingData.NTOtoFailed;
                    ThrustEngineTurningOff = Math.Max(ThrustEngineTurningOff, ThrustOEI);

                    (sx, Vx, ax, L, D, CL, CD) = CalculateVx(Alpha, V0, s0, ThrustEngineTurningOff, TimeStep, true);
                    TotalTime += TimeStep;
                    T = ThrustEngineTurningOff * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
                    Utilities.AddAccelerationGoPerformance(TotalTime, sx, Vx, ax, T, L, D, CL, CD);
                }
                V0 = Vx;
                s0 = sx;
            }
            return (sx, ax);
        }
        public static double CalculateFrenataOEI(double Vr, double Vf, double Alpha, double TotalThrust, double TimeStep)
        {
            double L = 0, Vx = 0, sx = 0, T, TotalTime = 0, V0 = 0, s0 = 0, ax;
            double D, CL, CD;
            double MuBrakingApplied;
            double ReactionTime = BrakingData.ReactionTime; // [s]
            double BrakeDelay = BrakingData.BrakeDelay; // [s]
            double ThrustOEI = (100 + BrakingData.ThrustIncrementOEI) / 100 * (Engine.NumberOfEngines - 1) * TotalThrust / Engine.NumberOfEngines;
            double TimeFromFailure = 0;
            double KLiftDumpers = 1;
            bool isOEI = false;
            int NEngines = Engine.NumberOfEngines;
            double M = AnalysisData.M;
            double K_BrakingForce = 0;

            (sx, Vx, ax, L, D, CL, CD)  = PerfoFunction.CalculateVx(Alpha, V0, s0, TotalThrust, 0.0, false);
            T = TotalThrust * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
            Utilities.AddAccelerationStopPerformance(TotalTime, sx, Vx, ax, T, 0.0, L, D, CL, CD);

            while (L<M*9.81)
            {

                if (isOEI == false && Vx < Vf)
                {
                    // Prima failure
                    (sx, Vx, ax, L, D, CL, CD) = PerfoFunction.CalculateVx(Alpha, V0, s0, TotalThrust, TimeStep, false);
                    V0 = Vx;
                    s0 = sx;
                    TotalTime += TimeStep;
                    T = TotalThrust * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
                    Utilities.AddAccelerationStopPerformance(TotalTime, sx, Vx, ax, T, 0.0, L, D, CL, CD);
                }
                else
                {
                    // Dopo failure
                    isOEI = true;

                    // Il pilota ritarda l'applicazione del freno
                    while (TimeFromFailure < (ReactionTime + BrakeDelay))
                    {
                        // Il motore guasto si spegne gradualmente con un tempo pari a NTOtoFailed
                        double ThrustEngineTurningOff = TotalThrust - (TotalThrust - ThrustOEI) * TimeFromFailure / BrakingData.NTOtoFailed;
                        ThrustEngineTurningOff = Math.Max(ThrustEngineTurningOff, ThrustOEI);

                        TimeFromFailure += TimeStep;
                        (sx, Vx, ax, L, D, CL, CD) = PerfoFunction.CalculateVx(Alpha, V0, s0, ThrustEngineTurningOff, TimeStep, true);
                        V0 = Vx;
                        s0 = sx;
                        TotalTime += TimeStep;
                        T = ThrustEngineTurningOff * Form_Engine.Get_T_T0_T0N(Vx * 1.944);
                        Utilities.AddAccelerationStopPerformance(TotalTime, sx, Vx, ax, T, 0.0, L, D, CL, CD);
                    }

                    if (BrakingData.MuInputMethod == 1) MuBrakingApplied = BrakingData.MuBraking;
                    else MuBrakingApplied = MathMethods.Interp1(VarGlobal.KTAS_mubraking, VarGlobal.mu_braking, Vx * 1.944);
                    
                    KLiftDumpers += (BrakingData.KLiftDumpersOEI - 1)/ BrakingData.DelayOfSpoilers * TimeStep;
                    KLiftDumpers = Math.Max(BrakingData.KLiftDumpersOEI, KLiftDumpers);

                    // Considero il tempo necessario per raggiungere la pressione massima dei freni
                    K_BrakingForce += 1 / BrakingData.TimeToFullPressure * TimeStep;
                    K_BrakingForce = Math.Min(1, K_BrakingForce);
                    double BrakingForce = K_BrakingForce*(M * 9.81 * BrakingData.PercentWeight/100 - KLiftDumpers * L) * MuBrakingApplied;

                    // Calcolo la forza esercitata dai motori rimanenti messi in Idle o reverse
                    double ThrustIdle;
                    if (AnalysisData.ThrustReverseActive)
                    {
                        ThrustIdle = TotalThrust * (NEngines - 1) / NEngines * Form_Engine.Get_T_T0_MXR(Vx * 1.944);
                    }
                    else
                    {
                        ThrustIdle = TotalThrust * (NEngines - 1) / NEngines * Form_Engine.Get_T_T0_GID(Vx * 1.944);
                    }
                    
                    ThrustOEI = TotalThrust * (NEngines - 1) / NEngines * Form_Engine.Get_T_T0_T0N(Vx * 1.944);

                    // I motori passano in idle con un tempo di NTOtoIdle. Sommo il valore alla braking force
                    T = ThrustOEI - (ThrustOEI - ThrustIdle) * (TimeFromFailure - ReactionTime - BrakeDelay) / BrakingData.NTOtoGID;
                    T = Math.Max(ThrustIdle, T);

                    // Spinta opposta alla resistenza. Metto segno -
                    double Fx = BrakingForce - T;

                    (sx, Vx, ax, L, D, CL, CD) = PerfoFunction.CalculateVxBraking(Alpha, V0, s0, Fx, TimeStep);
                    V0 = Vx;
                    s0 = sx;
                    TotalTime += TimeStep;
                    TimeFromFailure += TimeStep;
                    Utilities.AddAccelerationStopPerformance(TotalTime, sx, Vx, ax, T, BrakingForce, L, D, CL, CD);

                    if (Vx < 0) break;
                }

            }

            return sx;

        }
        public static double CalculateRequiredThrust(double TOFL_required)
        {
            double Alpha = AnalysisData.AlphaWing;
            double TimeStep = AnalysisData.TimeStep;

            double CalcTOFL;
            double Thrust = 0;
            double a = 0;
            double b = 200000;
            int NEngines = Engine.NumberOfEngines;
            int Counter = 0;

            while (Math.Abs(b - a) > 1E-2 && Counter <= 1000)
            {
                Thrust = (a + b) / 2.0;
                (CalcTOFL, _, _, _) = PerfoFunction.CalculateAEO(Alpha, NEngines * Thrust, TimeStep);

                if (Math.Abs(CalcTOFL - TOFL_required) < 1)
                {
                    break;
                }
                else if ((CalcTOFL - TOFL_required) > 0)
                {
                    a = Thrust;
                }
                else
                {
                    b = Thrust;
                }

                Counter++;
                if (Counter == 1000)
                {
                    throw new Exception("Did not converge!");
                }
            }
            double RequiredThrust = Thrust;
            return RequiredThrust;
        }
        public static (double sx_airborne, double ROC, double SecondGradient, double V2, double theta_end) CalculateAirborne(double s0x, double V0x)
        {
            // Same AoA as liftoff -> same CL
            double CL, D, CD, T, L;
            double S = AnalysisData.S;
            double Oswald = Aero.Oswald;
            double AR = AnalysisData.AR;
            double CD0 = Aero.CD0;
            double T0 = Engine.T0_SingleEngine;
            double M = AnalysisData.M;
            double TimeStep = AnalysisData.TimeStep;

            // Rimuovo effetto suolo

            double VlofVs = AnalysisData.VlofVs;
            CL = (1 / Math.Pow(VlofVs, 2)) * Aero.CLmax;
            CD = CD0 + Math.Pow(CL, 2) / (Math.PI * Oswald * AR);

            double sy_airborne = 0; double sx_airborne = s0x; double Vx_airborne = V0x;
            double aT, ay, sT = s0x, VT = 0;
            int NEngines = Engine.NumberOfEngines;

            double total_time = TimeHistory.AccelerationGoPerformance.Time.Last();

            // First TimeStep
            T = NEngines * T0 * Form_Engine.Get_T_T0_T0N(Vx_airborne * 1.944);
            D = CD * 0.5 * VarGlobal.rho * Math.Pow(Vx_airborne, 2) * S;
            double[] fun = new double[30];
            double[] gamma = new double[fun.Length];
            double step = 3 * Math.PI / 180 / (gamma.Length - 1);
            double R, gamma_end = 0, gamma0 = 0;


            while (sy_airborne < 50 / 3.281)
            {
                aT = (T - D) / M;
                VT = V0x + aT * TimeStep;
                sT += V0x * TimeStep + 0.5 * aT * Math.Pow(TimeStep, 2);
                T = NEngines * T0 * Form_Engine.Get_T_T0_T0N(VT * 1.944);
                L = CL * 0.5 * VarGlobal.rho * Math.Pow(VT, 2) * S;
                D = CD * 0.5 * VarGlobal.rho * Math.Pow(VT, 2) * S;

                for (int i = 0; i < gamma.Length; i++)
                {
                    gamma[i] = gamma0 + i * step;
                    ay = (L - M * 9.81 * Math.Cos(gamma[i])) / M;
                    R = Math.Pow(VT, 2) / ay;
                    fun[i] = sT - R * gamma[i];
                }
                gamma_end = MathMethods.FindZero(gamma, fun, 1E-6);
                ay = (L - M * 9.81 * Math.Cos(gamma_end)) / M;
                R = Math.Pow(VT, 2) / ay;
                sy_airborne = R * (1 - Math.Cos(gamma_end));
                sx_airborne = R * Math.Sin(gamma_end);
                V0x = VT;
                gamma0 = gamma_end;
                total_time += TimeStep;
                double grad = (T - D) / (M * 9.81)*100;

                Utilities.AddAirbornePerformance(total_time, sx_airborne, sy_airborne, VT * Math.Cos(gamma0), VT * Math.Sin(gamma0), T, L, gamma_end, D, CL, CD, grad);
            }

            CD -= Aero.CDLandingGear;
            D = CD * 0.5 * VarGlobal.rho * Math.Pow(VT, 2) * S;
            double SecondGradient = (T - D) / (M * 9.81) * 100;

            // Csi = (y[end] - y[end-1]) / (y_shouldbe - y[end-1])
            int N = TimeHistory.AirbornePerformance.DistanceY.Count;
            double Csi = (TimeHistory.AirbornePerformance.DistanceY[N - 1] - TimeHistory.AirbornePerformance.DistanceY[N - 2]) / (50 / 3.281 - TimeHistory.AirbornePerformance.DistanceY[N - 2]);
            Utilities.CorrectLastStep("Airborne", Csi);

            // Modifico il valore del CD nel detailed report
            TimeHistory.AirbornePerformance.CD[TimeHistory.AirbornePerformance.CD.Count - 1] = CD;
            TimeHistory.AirbornePerformance.Gradient[TimeHistory.AirbornePerformance.Gradient.Count - 1] = SecondGradient;

            double V2 = VT;
            double ROC = VT * Math.Sin(gamma_end);

            return (sx_airborne, SecondGradient, ROC, V2, gamma_end);
        }
        public static (double sx_airborne, double ROC, double SecondGradient, double V2, double theta_end) CalculateAirborneOEI(double V0x, double TotalThrust)
        {
            double GroundRoll = TimeHistory.AccelerationGoPerformance.DistanceX[TimeHistory.AccelerationGoPerformance.DistanceX.Count - 1];
            int NEngines = Engine.NumberOfEngines;
            double ThrustOEI = (100 + BrakingData.ThrustIncrementOEI) / 100 * (NEngines - 1) * TotalThrust / NEngines;

            // Same AoA as liftoff -> same CL
            double CL, D, CD, T, L, s0x=0;
            double S = AnalysisData.S;
            double Oswald = Aero.Oswald;
            double AR = AnalysisData.AR;
            double CD0 = Aero.CD0;
            double T0 = Engine.T0_SingleEngine;
            double M = AnalysisData.M;
            double TimeStep = AnalysisData.TimeStep;


            double MuBrakingApplied = 0;
            if (BrakingData.MuInputMethod == 1) MuBrakingApplied = BrakingData.MuBraking;
            else MuBrakingApplied = MathMethods.Interp1(VarGlobal.KTAS_mubraking, VarGlobal.mu_braking, V0x * 1.944);

            double Kes;
            if (AnalysisData.BGround == 0 || AnalysisData.HGround == 0 || !AnalysisData.IsGroundEffectActive) Kes = 1;
            else Kes = Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2) / (1 + Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2));

            double VlofVs = AnalysisData.VlofVs;
            CL = (1 / Math.Pow(VlofVs, 2)) * Aero.CLmax;
            CD = CD0 + Math.Pow(CL, 2) / (Math.PI * Oswald * AR) * Kes;

            double sy_airborne = 0; double sx_airborne = s0x; double Vx_airborne = V0x;
            double aT, ay, sT = s0x, VT = 0;

            double total_time = TimeHistory.AccelerationGoPerformance.Time.Last();

            // First TimeStep
            T = ThrustOEI * Form_Engine.Get_T_T0_T0N(Vx_airborne * 1.944);
            D = CD * 0.5 * VarGlobal.rho * Math.Pow(Vx_airborne, 2) * S;
            double[] fun = new double[30];
            double[] gamma = new double[fun.Length];
            double step = 3 * Math.PI / 180 / (gamma.Length - 1);
            double R, gamma_end = 0, gamma0 = 0;


            while (sy_airborne < 50 / 3.281)
            {
                if (AnalysisData.BGround == 0 || AnalysisData.HGround == 0 || !AnalysisData.IsGroundEffectActive) Kes = 1;
                else Kes = Math.Pow(16 * (AnalysisData.HGround+sy_airborne) / AnalysisData.BGround, 2) / (1 + Math.Pow(16 * (AnalysisData.HGround+sy_airborne) / AnalysisData.BGround, 2));
                CD = CD0 + Math.Pow(CL, 2) / (Math.PI * Oswald * AR) * Kes;

                aT = (T - D) / M;
                VT = V0x + aT * TimeStep;
                sT += V0x * TimeStep + 0.5 * aT * Math.Pow(TimeStep, 2);
                T = ThrustOEI * Form_Engine.Get_T_T0_T0N(VT * 1.944);
                L = CL * 0.5 * VarGlobal.rho * Math.Pow(VT, 2) * S;
                D = CD * 0.5 * VarGlobal.rho * Math.Pow(VT, 2) * S;

                for (int i = 0; i < gamma.Length; i++)
                {
                    gamma[i] = gamma0 + i * step;
                    ay = (L - M * 9.81 * Math.Cos(gamma[i])) / M;
                    R = Math.Pow(VT, 2) / ay;
                    fun[i] = sT - R * gamma[i];
                }
                gamma_end = MathMethods.FindZero(gamma, fun, 1E-6);
                ay = (L - M * 9.81 * Math.Cos(gamma_end)) / M;
                R = Math.Pow(VT, 2) / ay;
                sy_airborne = R * (1 - Math.Cos(gamma_end));
                sx_airborne = R * Math.Sin(gamma_end);
                V0x = VT;
                gamma0 = gamma_end;
                total_time += TimeStep;
                double grad = (T - D) / (M * 9.81)*100;

                Utilities.AddAirbornePerformance(total_time, sx_airborne+GroundRoll, sy_airborne, VT * Math.Cos(gamma0), VT * Math.Sin(gamma0), T, L, gamma_end, D, CL, CD, grad);
            }

            CD -= Aero.CDLandingGear;
            D = CD * 0.5 * VarGlobal.rho * Math.Pow(VT, 2) * S;

            double V2 = VT;
            double ROC = VT * Math.Sin(gamma_end);
            double SecondGradient = (T - D) / (M * 9.81)*100;

            // Csi = (y[end] - y[end-1]) / (y_shouldbe - y[end-1])
            int N = TimeHistory.AirbornePerformance.DistanceY.Count;
            double Csi = (TimeHistory.AirbornePerformance.DistanceY[N - 1] - TimeHistory.AirbornePerformance.DistanceY[N - 2]) / (50 / 3.281 - TimeHistory.AirbornePerformance.DistanceY[N - 2]);
            Utilities.CorrectLastStep("Airborne", Csi);

            // Modifico il valore del CD nel detailed report
            TimeHistory.AirbornePerformance.CD[TimeHistory.AirbornePerformance.CD.Count - 1] = CD;
            TimeHistory.AirbornePerformance.Gradient[TimeHistory.AirbornePerformance.Gradient.Count - 1] = SecondGradient;

            return (sx_airborne, SecondGradient, ROC, V2, gamma_end);
        }
        public static (double SxGlide, double SxFlare, double ThetaImpact, double AlphaImpact, double VerticalSpeedImpact) CalculateAirborneLanding()
        {
            double Vs = PerfoFunction.CalculateVs("landing");
            double Vapp = AnalysisData.VappVs * Vs;

            double M = AnalysisData.M;
            double S = AnalysisData.S;
            double AR = AnalysisData.AR;
            double TimeStep = AnalysisData.TimeStep;

            double Lapp = M * 9.81;
            double CLapp = Lapp / (0.5 * VarGlobal.rho * Math.Pow(Vapp, 2) * S);
            double AlphaApp = MathMethods.Interp1(Aero.CLArray, Aero.AlphaArray, CLapp);

            double ThetaApp = AlphaApp + AnalysisData.GammaApp;
            double SxGlide = (AnalysisData.StartingHeight - AnalysisData.FlareHeight) / 3.281 / Math.Tan(Math.Abs(AnalysisData.GammaApp) / 180 * Math.PI);
            double Dapp = (Aero.CD0 + CLapp * CLapp / (Math.PI * AR * Aero.Oswald)) * (0.5 * VarGlobal.rho * Vapp * Vapp * S);
            double CDapp = Dapp / (0.5 * VarGlobal.rho * Vapp * Vapp * S);
            double Tapp = AnalysisData.GammaApp / 180 * Math.PI * M * 9.81 + Dapp;
            double SzApp = AnalysisData.FlareHeight / 3.281;
            double Straj = SxGlide / Math.Cos(AnalysisData.GammaApp / 180 * Math.PI);
            double TimeApp = Straj / Vapp;

            Utilities.AddAirbornePerformanceLanding(0, 0, AnalysisData.StartingHeight/3.281, Vapp * Math.Cos(AnalysisData.GammaApp / 180 * Math.PI), Vapp * Math.Sin(AnalysisData.GammaApp / 180 * Math.PI), Tapp, Lapp, AlphaApp, ThetaApp, Dapp, CLapp, CDapp);
            Utilities.AddAirbornePerformanceLanding(TimeApp, SxGlide, SzApp, Vapp * Math.Cos(AnalysisData.GammaApp / 180 * Math.PI), Vapp * Math.Sin(AnalysisData.GammaApp / 180 * Math.PI), Tapp, Lapp, AlphaApp, ThetaApp, Dapp, CLapp, CDapp);


            double ay = 0, V0x = Vapp, R = 0, sT = 0, gamma0 = AnalysisData.GammaApp / 180 * Math.PI;
            double[] fun = new double[50];
            double[] gamma = new double[fun.Length];
            double step = Math.Abs(AnalysisData.GammaApp-1) * Math.PI / 180 / (gamma.Length - 1);

            double SxFlare = 0;

            while (SzApp > 0)
            {
                double aT = (Tapp - Dapp) / M;
                double VT = V0x + aT * TimeStep;
                sT = V0x * TimeStep + 0.5 * aT * Math.Pow(TimeStep, 2);

                // Ground effect
                double Kes;
                if (AnalysisData.BGround == 0 || AnalysisData.HGround == 0 || !AnalysisData.IsGroundEffectActive) Kes = 1;
                else Kes = Math.Pow(16 * (AnalysisData.HGround + SzApp) / AnalysisData.BGround, 2) / (1 + Math.Pow(16 * (AnalysisData.HGround + SzApp) / AnalysisData.BGround, 2));


                // New aerodynamic due to rotation
                AlphaApp += AnalysisData.OmegaFlare * TimeStep;
                CLapp = MathMethods.Interp1(Aero.AlphaArray, Aero.CLArray, AlphaApp);
                CDapp = Aero.CD0 + CLapp * CLapp / (Math.PI * AR * Aero.Oswald) * Kes;
                Lapp = CLapp * 0.5 * VarGlobal.rho * Math.Pow(VT, 2) * S;
                Dapp = CDapp * 0.5 * VarGlobal.rho * Math.Pow(VT, 2) * S;


                for (int i = 0; i < gamma.Length; i++)
                {
                    gamma[i] = gamma0 + i * step;
                    ay = (Lapp - M * 9.81 * Math.Cos(gamma[i])) / M;
                    R = Math.Abs(Math.Pow(VT, 2) / ay);
                    fun[i] = sT - R * gamma[i];
                }
                double d_gamma = MathMethods.FindZero(gamma, fun, 1E-6);
                ay = (Lapp - M * 9.81 * Math.Cos(d_gamma)) / M;
                R = Math.Abs(Math.Pow(VT, 2) / ay);

                SzApp += R * (+Math.Cos(gamma0) - Math.Cos(gamma0 + d_gamma));
                SxFlare += R * (Math.Sin(Math.Abs(gamma0)) - Math.Sin(Math.Abs(gamma0 + d_gamma)));

                gamma0 += d_gamma;
                V0x = VT;
                TimeApp += TimeStep;
                ThetaApp = AlphaApp + (gamma0*180/Math.PI);

                Utilities.AddAirbornePerformanceLanding(TimeApp, SxGlide + SxFlare, SzApp, VT * Math.Cos(gamma0), VT * Math.Sin(gamma0), Tapp, Lapp, AlphaApp, ThetaApp, Dapp, CLapp, CDapp);

                if (gamma0 > 0)
                {
                    MessageBox.Show("Missed landing: flare is not rightly set", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                }
            }            

            // Csi = (y[end] - y[end-1]) / (y_shouldbe - y[end-1])
            int count = TimeHistory.AirbornePerformance.DistanceY.Count;
            double Csi = (0 - TimeHistory.AirbornePerformance.DistanceY[count - 2]) / (TimeHistory.AirbornePerformance.DistanceY[count - 1] - TimeHistory.AirbornePerformance.DistanceY[count - 2]);
            Utilities.CorrectLastStep("AirborneLanding", Csi);

            double GammaImpact = gamma0 * 180 / Math.PI;
            double AlphaImpact = AlphaApp;

            // Output
            double ThetaImpact = AlphaImpact + GammaImpact;
            double VerticalSpeedImpact = V0x * Math.Sin(GammaImpact / 180 * Math.PI);
            double HorizontalSpeedImpact = V0x * Math.Cos(GammaImpact / 180 * Math.PI);

            return (SxGlide, SxFlare, ThetaImpact, AlphaImpact, VerticalSpeedImpact);
        }
    }
}