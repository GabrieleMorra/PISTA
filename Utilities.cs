// BSD 3-Clause License
// Copyright (c) 2025, PhD Gabriele Morra
// All rights reserved.
//
// Redistribution and use are permitted under specific conditions. See LICENSE.txt for details.


using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;
using MathNet.Numerics.Interpolation;
using System.Linq;
using MathNet.Numerics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Diagnostics;
using Microsoft.VisualBasic.ApplicationServices;

namespace PISTA
{
    public class Utilities
    {
        public static void AddAccelerationStopPerformance(double time, double distanceX, double speedX, double accelerationX, double thrust, double brake, double lift, double drag, double CL, double CD)
        {
            TimeHistory.AccelerationStopPerformance.Time.Add(time);
            TimeHistory.AccelerationStopPerformance.DistanceX.Add(distanceX);
            TimeHistory.AccelerationStopPerformance.SpeedX.Add(speedX);
            TimeHistory.AccelerationStopPerformance.AccelerationX.Add(accelerationX);
            TimeHistory.AccelerationStopPerformance.Thrust.Add(thrust);
            TimeHistory.AccelerationStopPerformance.Brake.Add(brake);
            TimeHistory.AccelerationStopPerformance.Lift.Add(lift);
            TimeHistory.AccelerationStopPerformance.Drag.Add(drag);
            TimeHistory.AccelerationStopPerformance.CL.Add(CL);
            TimeHistory.AccelerationStopPerformance.CD.Add(CD);
            TimeHistory.AccelerationStopPerformance.Efficiency.Add(CL/CD);
        }
        public static void AddAccelerationGoPerformance(double time, double distanceX, double speedX, double accelerationX, double thrust, double lift, double drag, double CL, double CD)
        {
            TimeHistory.AccelerationGoPerformance.Time.Add(time);
            TimeHistory.AccelerationGoPerformance.DistanceX.Add(distanceX);
            TimeHistory.AccelerationGoPerformance.SpeedX.Add(speedX);
            TimeHistory.AccelerationGoPerformance.AccelerationX.Add(accelerationX);
            TimeHistory.AccelerationGoPerformance.Thrust.Add(thrust);
            TimeHistory.AccelerationGoPerformance.Lift.Add(lift);
            TimeHistory.AccelerationGoPerformance.Drag.Add(drag);
            TimeHistory.AccelerationGoPerformance.CL.Add(CL);
            TimeHistory.AccelerationGoPerformance.CD.Add(CD);
            TimeHistory.AccelerationGoPerformance.Efficiency.Add(CL / CD);
        }
        public static void AddAirbornePerformance(double time, double distanceX, double distanceY, double speedX, double speedY, double thrust, double lift, double rampAngle, double drag, double CL, double CD, double grad)
        {
            TimeHistory.AirbornePerformance.Time.Add(time);
            TimeHistory.AirbornePerformance.DistanceX.Add(distanceX);
            TimeHistory.AirbornePerformance.DistanceY.Add(distanceY);
            TimeHistory.AirbornePerformance.SpeedX.Add(speedX);
            TimeHistory.AirbornePerformance.SpeedY.Add(speedY);
            TimeHistory.AirbornePerformance.Thrust.Add(thrust);
            TimeHistory.AirbornePerformance.Lift.Add(lift);
            TimeHistory.AirbornePerformance.RampAngle.Add(rampAngle);
            TimeHistory.AirbornePerformance.Drag.Add(drag);
            TimeHistory.AirbornePerformance.CL.Add(CL);
            TimeHistory.AirbornePerformance.CD.Add(CD);
            TimeHistory.AirbornePerformance.Efficiency.Add(CL / CD);
            TimeHistory.AirbornePerformance.Gradient.Add(grad);
        }

        public static void AddAirbornePerformanceLanding(double time, double distanceX, double distanceY, double speedX, double speedY, double thrust, double lift, double Alpha, double Theta, double drag, double CL, double CD)
        {
            TimeHistory.AirbornePerformance.Time.Add(time);
            TimeHistory.AirbornePerformance.DistanceX.Add(distanceX);
            TimeHistory.AirbornePerformance.DistanceY.Add(distanceY);
            TimeHistory.AirbornePerformance.SpeedX.Add(speedX);
            TimeHistory.AirbornePerformance.SpeedY.Add(speedY);
            TimeHistory.AirbornePerformance.Thrust.Add(thrust);
            TimeHistory.AirbornePerformance.Lift.Add(lift);
            TimeHistory.AirbornePerformance.Alpha.Add(Alpha);
            TimeHistory.AirbornePerformance.Theta.Add(Theta);
            TimeHistory.AirbornePerformance.Drag.Add(drag);
            TimeHistory.AirbornePerformance.CL.Add(CL);
            TimeHistory.AirbornePerformance.CD.Add(CD);
            TimeHistory.AirbornePerformance.Efficiency.Add(CL / CD);
        }
        public static void ClearPerformanceData()
        {
            TimeHistory.AccelerationStopPerformance.Time.Clear();
            TimeHistory.AccelerationStopPerformance.DistanceX.Clear();
            TimeHistory.AccelerationStopPerformance.SpeedX.Clear();
            TimeHistory.AccelerationStopPerformance.AccelerationX.Clear();
            TimeHistory.AccelerationStopPerformance.Thrust.Clear();
            TimeHistory.AccelerationStopPerformance.Brake.Clear();
            TimeHistory.AccelerationStopPerformance.Lift.Clear();
            TimeHistory.AccelerationStopPerformance.Drag.Clear();
            TimeHistory.AccelerationStopPerformance.CL.Clear();
            TimeHistory.AccelerationStopPerformance.CD.Clear();
            TimeHistory.AccelerationStopPerformance.Efficiency.Clear();


            TimeHistory.AccelerationGoPerformance.Time.Clear();
            TimeHistory.AccelerationGoPerformance.DistanceX.Clear();
            TimeHistory.AccelerationGoPerformance.SpeedX.Clear();
            TimeHistory.AccelerationGoPerformance.AccelerationX.Clear();
            TimeHistory.AccelerationGoPerformance.Thrust.Clear();
            TimeHistory.AccelerationGoPerformance.Lift.Clear();
            TimeHistory.AccelerationGoPerformance.Drag.Clear();
            TimeHistory.AccelerationGoPerformance.CL.Clear();
            TimeHistory.AccelerationGoPerformance.CD.Clear();
            TimeHistory.AccelerationGoPerformance.Efficiency.Clear();

            TimeHistory.AirbornePerformance.Time.Clear();
            TimeHistory.AirbornePerformance.DistanceX.Clear();
            TimeHistory.AirbornePerformance.DistanceY.Clear();
            TimeHistory.AirbornePerformance.SpeedX.Clear();
            TimeHistory.AirbornePerformance.SpeedY.Clear();
            TimeHistory.AirbornePerformance.Thrust.Clear();
            TimeHistory.AirbornePerformance.Lift.Clear();
            TimeHistory.AirbornePerformance.RampAngle.Clear();
            TimeHistory.AirbornePerformance.Alpha.Clear();
            TimeHistory.AirbornePerformance.Theta.Clear();
            TimeHistory.AirbornePerformance.Drag.Clear();
            TimeHistory.AirbornePerformance.CL.Clear();
            TimeHistory.AirbornePerformance.CD.Clear();
            TimeHistory.AirbornePerformance.Efficiency.Clear();
            TimeHistory.AirbornePerformance.Gradient.Clear();
    }
        public static Form_TO FormTakeOff;
        public static double[,] ReadTable(string csvString)
        {
            // Converti la stringa CSV in una lista di array di double
            List<string[]> lines = new List<string[]>();
            using (StringReader reader = new StringReader(csvString))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Split(';');
                    lines.Add(values);
                }
            }

            // Converti la lista in un array bidimensionale rimuovendo la prima riga
            double[,] doubleArray = new double[lines.Count - 1, lines[0].Length];

            for (int i = 1; i < lines.Count; i++)
            {
                for (int j = 0; j < lines[i].Length; j++)
                {
                    if (double.TryParse(lines[i][j], out double value)) doubleArray[i - 1, j] = value;
                    else throw new ArgumentException($"Impossibile convertire in un numero.");
                }
            }

            return doubleArray;
        }

        public static void CorrectLastStep(string PerformanceToCorrect, double Csi)
        {
            switch (PerformanceToCorrect)
            {
                case "AccelerationStop":

                    // Penultimi elementi
                    double x0 = TimeHistory.AccelerationStopPerformance.Time.ElementAt(TimeHistory.AccelerationStopPerformance.Time.Count - 2);
                    double x1 = TimeHistory.AccelerationStopPerformance.DistanceX.ElementAt(TimeHistory.AccelerationStopPerformance.DistanceX.Count - 2);                    
                    double x2 = TimeHistory.AccelerationStopPerformance.SpeedX.ElementAt(TimeHistory.AccelerationStopPerformance.SpeedX.Count - 2);
                    double x3 = TimeHistory.AccelerationStopPerformance.AccelerationX.ElementAt(TimeHistory.AccelerationStopPerformance.AccelerationX.Count - 2);
                    double x4 = TimeHistory.AccelerationStopPerformance.Thrust.ElementAt(TimeHistory.AccelerationStopPerformance.Thrust.Count - 2);
                    double x5 = TimeHistory.AccelerationStopPerformance.Brake.ElementAt(TimeHistory.AccelerationStopPerformance.Brake.Count - 2);
                    double x6 = TimeHistory.AccelerationStopPerformance.Lift.ElementAt(TimeHistory.AccelerationStopPerformance.Lift.Count - 2);
                    double x7 = TimeHistory.AccelerationStopPerformance.Drag.ElementAt(TimeHistory.AccelerationStopPerformance.Drag.Count - 2);
                    double x8 = TimeHistory.AccelerationStopPerformance.CL.ElementAt(TimeHistory.AccelerationStopPerformance.CL.Count - 2);
                    double x9 = TimeHistory.AccelerationStopPerformance.CD.ElementAt(TimeHistory.AccelerationStopPerformance.CD.Count - 2);
                    double xa = TimeHistory.AccelerationStopPerformance.Efficiency.ElementAt(TimeHistory.AccelerationStopPerformance.Efficiency.Count - 2);

                    // Ultimi elementi
                    double y0 = TimeHistory.AccelerationStopPerformance.Time.ElementAt(TimeHistory.AccelerationStopPerformance.Time.Count - 1);
                    double y1 = TimeHistory.AccelerationStopPerformance.DistanceX.ElementAt(TimeHistory.AccelerationStopPerformance.Time.Count - 1);
                    double y2 = TimeHistory.AccelerationStopPerformance.SpeedX.ElementAt(TimeHistory.AccelerationStopPerformance.SpeedX.Count - 1);
                    double y3 = TimeHistory.AccelerationStopPerformance.AccelerationX.ElementAt(TimeHistory.AccelerationStopPerformance.AccelerationX.Count - 1);
                    double y4 = TimeHistory.AccelerationStopPerformance.Thrust.ElementAt(TimeHistory.AccelerationStopPerformance.Thrust.Count - 1);
                    double y5 = TimeHistory.AccelerationStopPerformance.Brake.ElementAt(TimeHistory.AccelerationStopPerformance.Brake.Count - 1);
                    double y6 = TimeHistory.AccelerationStopPerformance.Lift.ElementAt(TimeHistory.AccelerationStopPerformance.Lift.Count - 1);
                    double y7 = TimeHistory.AccelerationStopPerformance.Drag.ElementAt(TimeHistory.AccelerationStopPerformance.Drag.Count - 1);
                    double y8 = TimeHistory.AccelerationStopPerformance.CL.ElementAt(TimeHistory.AccelerationStopPerformance.CL.Count - 1);
                    double y9 = TimeHistory.AccelerationStopPerformance.CD.ElementAt(TimeHistory.AccelerationStopPerformance.CD.Count - 1);
                    double ya = TimeHistory.AccelerationStopPerformance.Efficiency.ElementAt(TimeHistory.AccelerationStopPerformance.Efficiency.Count - 1);

                    double Csi0 = Csi * (y0 - x0) + x0;
                    double Csi1 = Csi * (y1 - x1) + x1;
                    double Csi2 = Csi * (y2 - x2) + x2;
                    double Csi3 = Csi * (y3 - x3) + x3;
                    double Csi4 = Csi * (y4 - x4) + x4;
                    double Csi5 = Csi * (y5 - x5) + x5;
                    double Csi6 = Csi * (y6 - x6) + x6;
                    double Csi7 = Csi * (y7 - x7) + x7;
                    double Csi8 = Csi * (y8 - x8) + x8;
                    double Csi9 = Csi * (y9 - x9) + x9;
                    double Csia = Csi * (ya - xa) + xa;

                    TimeHistory.AccelerationStopPerformance.Time[TimeHistory.AccelerationStopPerformance.Time.Count - 1] = Csi0;
                    TimeHistory.AccelerationStopPerformance.DistanceX[TimeHistory.AccelerationStopPerformance.DistanceX.Count - 1] = Csi1;
                    TimeHistory.AccelerationStopPerformance.SpeedX[TimeHistory.AccelerationStopPerformance.SpeedX.Count - 1] = Csi2;
                    TimeHistory.AccelerationStopPerformance.AccelerationX[TimeHistory.AccelerationStopPerformance.AccelerationX.Count - 1] = Csi3;
                    TimeHistory.AccelerationStopPerformance.Thrust[TimeHistory.AccelerationStopPerformance.Thrust.Count - 1] = Csi4;
                    TimeHistory.AccelerationStopPerformance.Brake[TimeHistory.AccelerationStopPerformance.Brake.Count - 1] = Csi5;
                    TimeHistory.AccelerationStopPerformance.Lift[TimeHistory.AccelerationStopPerformance.Lift.Count - 1] = Csi6;
                    TimeHistory.AccelerationStopPerformance.Drag[TimeHistory.AccelerationStopPerformance.Drag.Count - 1] = Csi7;
                    TimeHistory.AccelerationStopPerformance.CL[TimeHistory.AccelerationStopPerformance.CL.Count - 1] = Csi8;
                    TimeHistory.AccelerationStopPerformance.CD[TimeHistory.AccelerationStopPerformance.CD.Count - 1] = Csi9;
                    TimeHistory.AccelerationStopPerformance.Efficiency[TimeHistory.AccelerationStopPerformance.Efficiency.Count - 1] = Csia;

                    break;
                case "AccelerationGo":

                    // Penultimi elementi
                    x0 = TimeHistory.AccelerationGoPerformance.Time.ElementAt(TimeHistory.AccelerationGoPerformance.Time.Count - 2);
                    x1 = TimeHistory.AccelerationGoPerformance.DistanceX.ElementAt(TimeHistory.AccelerationGoPerformance.DistanceX.Count - 2);
                    x2 = TimeHistory.AccelerationGoPerformance.SpeedX.ElementAt(TimeHistory.AccelerationGoPerformance.SpeedX.Count - 2);
                    x3 = TimeHistory.AccelerationGoPerformance.AccelerationX.ElementAt(TimeHistory.AccelerationGoPerformance.AccelerationX.Count - 2);
                    x4 = TimeHistory.AccelerationGoPerformance.Thrust.ElementAt(TimeHistory.AccelerationGoPerformance.Thrust.Count - 2);
                    x5 = TimeHistory.AccelerationGoPerformance.Lift.ElementAt(TimeHistory.AccelerationGoPerformance.Lift.Count - 2);
                    x6 = TimeHistory.AccelerationGoPerformance.Drag.ElementAt(TimeHistory.AccelerationGoPerformance.Drag.Count - 2);
                    x7 = TimeHistory.AccelerationGoPerformance.CL.ElementAt(TimeHistory.AccelerationGoPerformance.CL.Count - 2);
                    x8 = TimeHistory.AccelerationGoPerformance.CD.ElementAt(TimeHistory.AccelerationGoPerformance.CD.Count - 2);
                    x9 = TimeHistory.AccelerationGoPerformance.Efficiency.ElementAt(TimeHistory.AccelerationGoPerformance.Efficiency.Count - 2);

                    // Ultimi elementi
                    y0 = TimeHistory.AccelerationGoPerformance.Time.ElementAt(TimeHistory.AccelerationGoPerformance.Time.Count - 1);
                    y1 = TimeHistory.AccelerationGoPerformance.DistanceX.ElementAt(TimeHistory.AccelerationGoPerformance.Time.Count - 1);
                    y2 = TimeHistory.AccelerationGoPerformance.SpeedX.ElementAt(TimeHistory.AccelerationGoPerformance.SpeedX.Count - 1);
                    y3 = TimeHistory.AccelerationGoPerformance.AccelerationX.ElementAt(TimeHistory.AccelerationGoPerformance.AccelerationX.Count - 1);
                    y4 = TimeHistory.AccelerationGoPerformance.Thrust.ElementAt(TimeHistory.AccelerationGoPerformance.Thrust.Count - 1);
                    y5 = TimeHistory.AccelerationGoPerformance.Lift.ElementAt(TimeHistory.AccelerationGoPerformance.Lift.Count - 1);
                    y6 = TimeHistory.AccelerationGoPerformance.Drag.ElementAt(TimeHistory.AccelerationGoPerformance.Drag.Count - 1);
                    y7 = TimeHistory.AccelerationGoPerformance.CL.ElementAt(TimeHistory.AccelerationGoPerformance.CL.Count - 1);
                    y8 = TimeHistory.AccelerationGoPerformance.CD.ElementAt(TimeHistory.AccelerationGoPerformance.CD.Count - 1);
                    y9 = TimeHistory.AccelerationGoPerformance.Efficiency.ElementAt(TimeHistory.AccelerationGoPerformance.Efficiency.Count - 1);

                    Csi0 = Csi * (y0 - x0) + x0;
                    Csi1 = Csi * (y1 - x1) + x1;
                    Csi2 = Csi * (y2 - x2) + x2;
                    Csi3 = Csi * (y3 - x3) + x3;
                    Csi4 = Csi * (y4 - x4) + x4;
                    Csi5 = Csi * (y5 - x5) + x5;
                    Csi6 = Csi * (y6 - x6) + x6;
                    Csi7 = Csi * (y7 - x7) + x7;
                    Csi8 = Csi * (y8 - x8) + x8;
                    Csi9 = Csi * (y9 - x9) + x9;

                    TimeHistory.AccelerationGoPerformance.Time[TimeHistory.AccelerationGoPerformance.Time.Count - 1] = Csi0;
                    TimeHistory.AccelerationGoPerformance.DistanceX[TimeHistory.AccelerationGoPerformance.DistanceX.Count - 1] = Csi1;
                    TimeHistory.AccelerationGoPerformance.SpeedX[TimeHistory.AccelerationGoPerformance.SpeedX.Count - 1] = Csi2;
                    TimeHistory.AccelerationGoPerformance.AccelerationX[TimeHistory.AccelerationGoPerformance.AccelerationX.Count - 1] = Csi3;
                    TimeHistory.AccelerationGoPerformance.Thrust[TimeHistory.AccelerationGoPerformance.Thrust.Count - 1] = Csi4;
                    TimeHistory.AccelerationGoPerformance.Lift[TimeHistory.AccelerationGoPerformance.Lift.Count - 1] = Csi5;
                    TimeHistory.AccelerationGoPerformance.Drag[TimeHistory.AccelerationGoPerformance.Drag.Count - 1] = Csi6;
                    TimeHistory.AccelerationGoPerformance.CL[TimeHistory.AccelerationGoPerformance.CL.Count - 1] = Csi7;
                    TimeHistory.AccelerationGoPerformance.CD[TimeHistory.AccelerationGoPerformance.CD.Count - 1] = Csi8;
                    TimeHistory.AccelerationGoPerformance.Efficiency[TimeHistory.AccelerationGoPerformance.Efficiency.Count - 1] = Csi9;

                    break;
                case "Airborne":

                    // Penultimi elementi
                    x0 = TimeHistory.AirbornePerformance.Time.ElementAt(TimeHistory.AirbornePerformance.Time.Count - 2);
                    x1 = TimeHistory.AirbornePerformance.DistanceX.ElementAt(TimeHistory.AirbornePerformance.DistanceX.Count - 2);
                    x2 = TimeHistory.AirbornePerformance.DistanceY.ElementAt(TimeHistory.AirbornePerformance.DistanceY.Count - 2);
                    x3 = TimeHistory.AirbornePerformance.SpeedX.ElementAt(TimeHistory.AirbornePerformance.SpeedX.Count - 2);
                    x4 = TimeHistory.AirbornePerformance.SpeedY.ElementAt(TimeHistory.AirbornePerformance.SpeedY.Count - 2);
                    x5 = TimeHistory.AirbornePerformance.Thrust.ElementAt(TimeHistory.AirbornePerformance.Thrust.Count - 2);
                    x6 = TimeHistory.AirbornePerformance.Lift.ElementAt(TimeHistory.AirbornePerformance.Lift.Count - 2);
                    x7 = TimeHistory.AirbornePerformance.RampAngle.ElementAt(TimeHistory.AirbornePerformance.RampAngle.Count - 2);
                    x8 = TimeHistory.AirbornePerformance.Drag.ElementAt(TimeHistory.AirbornePerformance.Drag.Count - 2);
                    x9 = TimeHistory.AirbornePerformance.CL.ElementAt(TimeHistory.AirbornePerformance.CL.Count - 2);
                    xa = TimeHistory.AirbornePerformance.CD.ElementAt(TimeHistory.AirbornePerformance.CD.Count - 2);
                    double xb = TimeHistory.AirbornePerformance.Efficiency.ElementAt(TimeHistory.AirbornePerformance.Efficiency.Count - 2);
                    double xc = TimeHistory.AirbornePerformance.Gradient.ElementAt(TimeHistory.AirbornePerformance.Gradient.Count - 2);

                    // Ultimi elementi
                    y0 = TimeHistory.AirbornePerformance.Time.ElementAt(TimeHistory.AirbornePerformance.Time.Count - 1);
                    y1 = TimeHistory.AirbornePerformance.DistanceX.ElementAt(TimeHistory.AirbornePerformance.Time.Count - 1);
                    y2 = TimeHistory.AirbornePerformance.DistanceY.ElementAt(TimeHistory.AirbornePerformance.Time.Count - 1);
                    y3 = TimeHistory.AirbornePerformance.SpeedX.ElementAt(TimeHistory.AirbornePerformance.SpeedX.Count - 1);
                    y4 = TimeHistory.AirbornePerformance.SpeedY.ElementAt(TimeHistory.AirbornePerformance.SpeedY.Count - 1);
                    y5 = TimeHistory.AirbornePerformance.Thrust.ElementAt(TimeHistory.AirbornePerformance.Thrust.Count - 1);
                    y6 = TimeHistory.AirbornePerformance.Lift.ElementAt(TimeHistory.AirbornePerformance.Lift.Count - 1);
                    y7 = TimeHistory.AirbornePerformance.RampAngle.ElementAt(TimeHistory.AirbornePerformance.RampAngle.Count - 1);
                    y8 = TimeHistory.AirbornePerformance.Drag.ElementAt(TimeHistory.AirbornePerformance.Drag.Count - 1);
                    y9 = TimeHistory.AirbornePerformance.CL.ElementAt(TimeHistory.AirbornePerformance.CL.Count - 1);
                    ya = TimeHistory.AirbornePerformance.CD.ElementAt(TimeHistory.AirbornePerformance.CD.Count - 1);
                    double yb = TimeHistory.AirbornePerformance.Efficiency.ElementAt(TimeHistory.AirbornePerformance.Efficiency.Count - 1);
                    double yc = TimeHistory.AirbornePerformance.Gradient.ElementAt(TimeHistory.AirbornePerformance.Gradient.Count - 1);

                    Csi0 = Csi * (y0 - x0) + x0;
                    Csi1 = Csi * (y1 - x1) + x1;
                    Csi2 = Csi * (y2 - x2) + x2;
                    Csi3 = Csi * (y3 - x3) + x3;
                    Csi4 = Csi * (y4 - x4) + x4;
                    Csi5 = Csi * (y5 - x5) + x5;
                    Csi6 = Csi * (y6 - x6) + x6;
                    Csi7 = Csi * (y7 - x7) + x7;
                    Csi8 = Csi * (y8 - x8) + x8;
                    Csi9 = Csi * (y9 - x9) + x9;
                    Csia = Csi * (ya - xa) + xa;
                    double Csib = Csi * (yb - xb) + xb;
                    double Csic = Csi * (yc - xc) + xc;

                    TimeHistory.AirbornePerformance.Time[TimeHistory.AirbornePerformance.Time.Count - 1] = Csi0;
                    TimeHistory.AirbornePerformance.DistanceX[TimeHistory.AirbornePerformance.DistanceX.Count - 1] = Csi1;
                    TimeHistory.AirbornePerformance.DistanceY[TimeHistory.AirbornePerformance.DistanceY.Count - 1] = Csi2;
                    TimeHistory.AirbornePerformance.SpeedX[TimeHistory.AirbornePerformance.SpeedX.Count - 1] = Csi3;
                    TimeHistory.AirbornePerformance.SpeedY[TimeHistory.AirbornePerformance.SpeedY.Count - 1] = Csi4;
                    TimeHistory.AirbornePerformance.Thrust[TimeHistory.AirbornePerformance.Thrust.Count - 1] = Csi5;
                    TimeHistory.AirbornePerformance.Lift[TimeHistory.AirbornePerformance.Lift.Count - 1] = Csi6;
                    TimeHistory.AirbornePerformance.RampAngle[TimeHistory.AirbornePerformance.RampAngle.Count - 1] = Csi7;
                    TimeHistory.AirbornePerformance.Drag[TimeHistory.AirbornePerformance.Drag.Count - 1] = Csi8;
                    TimeHistory.AirbornePerformance.CL[TimeHistory.AirbornePerformance.CL.Count - 1] = Csi9;
                    TimeHistory.AirbornePerformance.CD[TimeHistory.AirbornePerformance.CD.Count - 1] = Csia;
                    TimeHistory.AirbornePerformance.Efficiency[TimeHistory.AirbornePerformance.Efficiency.Count - 1] = Csib;
                    TimeHistory.AirbornePerformance.Gradient[TimeHistory.AirbornePerformance.Gradient.Count - 1] = Csic;

                    break;
                case "AirborneLanding":

                    // Penultimi elementi
                    x0 = TimeHistory.AirbornePerformance.Time.ElementAt(TimeHistory.AirbornePerformance.Time.Count - 2);
                    x1 = TimeHistory.AirbornePerformance.DistanceX.ElementAt(TimeHistory.AirbornePerformance.DistanceX.Count - 2);
                    x2 = TimeHistory.AirbornePerformance.DistanceY.ElementAt(TimeHistory.AirbornePerformance.DistanceY.Count - 2);
                    x3 = TimeHistory.AirbornePerformance.SpeedX.ElementAt(TimeHistory.AirbornePerformance.SpeedX.Count - 2);
                    x4 = TimeHistory.AirbornePerformance.SpeedY.ElementAt(TimeHistory.AirbornePerformance.SpeedY.Count - 2);
                    x5 = TimeHistory.AirbornePerformance.Thrust.ElementAt(TimeHistory.AirbornePerformance.Thrust.Count - 2);
                    x6 = TimeHistory.AirbornePerformance.Lift.ElementAt(TimeHistory.AirbornePerformance.Lift.Count - 2);
                    x7 = TimeHistory.AirbornePerformance.Alpha.ElementAt(TimeHistory.AirbornePerformance.Alpha.Count - 2);
                    x8 = TimeHistory.AirbornePerformance.Theta.ElementAt(TimeHistory.AirbornePerformance.Theta.Count - 2);
                    x9 = TimeHistory.AirbornePerformance.Drag.ElementAt(TimeHistory.AirbornePerformance.Drag.Count - 2);
                    xa = TimeHistory.AirbornePerformance.CL.ElementAt(TimeHistory.AirbornePerformance.CL.Count - 2);
                    xb = TimeHistory.AirbornePerformance.CD.ElementAt(TimeHistory.AirbornePerformance.CD.Count - 2);
                    xc = TimeHistory.AirbornePerformance.Efficiency.ElementAt(TimeHistory.AirbornePerformance.Efficiency.Count - 2);

                    // Ultimi elementi
                    y0 = TimeHistory.AirbornePerformance.Time.ElementAt(TimeHistory.AirbornePerformance.Time.Count - 1);
                    y1 = TimeHistory.AirbornePerformance.DistanceX.ElementAt(TimeHistory.AirbornePerformance.Time.Count - 1);
                    y2 = TimeHistory.AirbornePerformance.DistanceY.ElementAt(TimeHistory.AirbornePerformance.Time.Count - 1);
                    y3 = TimeHistory.AirbornePerformance.SpeedX.ElementAt(TimeHistory.AirbornePerformance.SpeedX.Count - 1);
                    y4 = TimeHistory.AirbornePerformance.SpeedY.ElementAt(TimeHistory.AirbornePerformance.SpeedY.Count - 1);
                    y5 = TimeHistory.AirbornePerformance.Thrust.ElementAt(TimeHistory.AirbornePerformance.Thrust.Count - 1);
                    y6 = TimeHistory.AirbornePerformance.Lift.ElementAt(TimeHistory.AirbornePerformance.Lift.Count - 1);
                    y7 = TimeHistory.AirbornePerformance.Alpha.ElementAt(TimeHistory.AirbornePerformance.Alpha.Count - 1);
                    y8 = TimeHistory.AirbornePerformance.Theta.ElementAt(TimeHistory.AirbornePerformance.Theta.Count - 1);
                    y9 = TimeHistory.AirbornePerformance.Drag.ElementAt(TimeHistory.AirbornePerformance.Drag.Count - 1);
                    ya = TimeHistory.AirbornePerformance.CL.ElementAt(TimeHistory.AirbornePerformance.CL.Count - 1);
                    yb = TimeHistory.AirbornePerformance.CD.ElementAt(TimeHistory.AirbornePerformance.CD.Count - 1);
                    yc = TimeHistory.AirbornePerformance.Efficiency.ElementAt(TimeHistory.AirbornePerformance.Efficiency.Count - 1);

                    Csi0 = Csi * (y0 - x0) + x0;
                    Csi1 = Csi * (y1 - x1) + x1;
                    Csi2 = Csi * (y2 - x2) + x2;
                    Csi3 = Csi * (y3 - x3) + x3;
                    Csi4 = Csi * (y4 - x4) + x4;
                    Csi5 = Csi * (y5 - x5) + x5;
                    Csi6 = Csi * (y6 - x6) + x6;
                    Csi7 = Csi * (y7 - x7) + x7;
                    Csi8 = Csi * (y8 - x8) + x8;
                    Csi9 = Csi * (y9 - x9) + x9;
                    Csia = Csi * (ya - xa) + xa;
                    Csib = Csi * (yb - xb) + xb;
                    Csic = Csi * (yc - xc) + xc;

                    TimeHistory.AirbornePerformance.Time[TimeHistory.AirbornePerformance.Time.Count - 1] = Csi0;
                    TimeHistory.AirbornePerformance.DistanceX[TimeHistory.AirbornePerformance.DistanceX.Count - 1] = Csi1;
                    TimeHistory.AirbornePerformance.DistanceY[TimeHistory.AirbornePerformance.DistanceY.Count - 1] = Csi2;
                    TimeHistory.AirbornePerformance.SpeedX[TimeHistory.AirbornePerformance.SpeedX.Count - 1] = Csi3;
                    TimeHistory.AirbornePerformance.SpeedY[TimeHistory.AirbornePerformance.SpeedY.Count - 1] = Csi4;
                    TimeHistory.AirbornePerformance.Thrust[TimeHistory.AirbornePerformance.Thrust.Count - 1] = Csi5;
                    TimeHistory.AirbornePerformance.Lift[TimeHistory.AirbornePerformance.Lift.Count - 1] = Csi6;
                    TimeHistory.AirbornePerformance.Alpha[TimeHistory.AirbornePerformance.Alpha.Count - 1] = Csi7;
                    TimeHistory.AirbornePerformance.Theta[TimeHistory.AirbornePerformance.Theta.Count - 1] = Csi8;
                    TimeHistory.AirbornePerformance.Drag[TimeHistory.AirbornePerformance.Drag.Count - 1] = Csi9;
                    TimeHistory.AirbornePerformance.CL[TimeHistory.AirbornePerformance.CL.Count - 1] = Csia;
                    TimeHistory.AirbornePerformance.CD[TimeHistory.AirbornePerformance.CD.Count - 1] = Csib;
                    TimeHistory.AirbornePerformance.Efficiency[TimeHistory.AirbornePerformance.Efficiency.Count - 1] = Csic;

                    break;
            }
        }

        public static Bitmap Plot(double[] x1, double[] y1, PictureBox pictureBox1, string xLabel = "", string yLabel = "",
                          double[] x2 = null, double[] y2 = null,
                          double[] x3 = null, double[] y3 = null,
                          double[] x4 = null, double[] y4 = null,
                          int markerSize = 10)  // Aggiungi un parametro opzionale per MarkerSize
        {
            Chart chart = new Chart();

            // Serie per la prima curva (y1 - blu)
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "y1",
                Color = System.Drawing.Color.Blue,
                IsVisibleInLegend = false,
                IsXValueIndexed = false, // Non indicizzato
                ChartType = x1.Length > 1 ? SeriesChartType.Line : SeriesChartType.Point,
                BorderWidth = 4,
                MarkerSize = markerSize  // Imposta la dimensione del marker
            };

            for (int i = 0; i < x1.Length; i++)
            {
                series1.Points.AddXY(x1[i], y1[i]);
            }

            chart.Series.Add(series1);

            // Serie per la seconda curva (y2 - rosso)
            if (x2 != null && y2 != null)
            {
                System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series
                {
                    Name = "y2",
                    Color = System.Drawing.Color.Red,
                    IsVisibleInLegend = false,
                    IsXValueIndexed = false, // Non indicizzato
                    ChartType = x2.Length > 1 ? SeriesChartType.Line : SeriesChartType.Point,
                    BorderWidth = 4,
                    MarkerStyle = MarkerStyle.Circle, // Imposta lo stile del marker
                    MarkerSize = markerSize  // Imposta la dimensione del marker
                };

                for (int i = 0; i < x2.Length; i++)
                {
                    series2.Points.AddXY(x2[i], y2[i]);
                }

                chart.Series.Add(series2);
            }

            // Serie per la terza curva (y3 - rosso)
            if (x3 != null && y3 != null)
            {
                System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series
                {
                    Name = "y3",
                    Color = System.Drawing.Color.Red,
                    IsVisibleInLegend = false,
                    IsXValueIndexed = false, // Non indicizzato
                    ChartType = x3.Length > 1 ? SeriesChartType.Line : SeriesChartType.Point,
                    BorderWidth = 4,
                    MarkerStyle = MarkerStyle.Circle, // Imposta lo stile del marker
                    MarkerSize = markerSize  // Imposta la dimensione del marker
                };

                for (int i = 0; i < x3.Length; i++)
                {
                    series3.Points.AddXY(x3[i], y3[i]);
                }

                chart.Series.Add(series3);
            }

            // Serie per la quarta curva (y4 - rosso)
            if (x4 != null && y4 != null)
            {
                System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series
                {
                    Name = "y4",
                    Color = System.Drawing.Color.Red,
                    IsVisibleInLegend = false,
                    IsXValueIndexed = false, // Non indicizzato
                    ChartType = x4.Length > 1 ? SeriesChartType.Line : SeriesChartType.Point,
                    BorderWidth = 4,
                    MarkerStyle = MarkerStyle.Circle, // Imposta lo stile del marker
                    MarkerSize = markerSize  // Imposta la dimensione del marker
                };

                for (int i = 0; i < x4.Length; i++)
                {
                    series4.Points.AddXY(x4[i], y4[i]);
                }

                chart.Series.Add(series4);
            }

            // Aggiunta dell'area del grafico
            chart.ChartAreas.Add(new ChartArea());

            // Impostazione manuale dei limiti degli assi X per evitare la distorsione
            double xMin = Math.Min(x1.Min(), Math.Min(x2?.Min() ?? double.MaxValue, Math.Min(x3?.Min() ?? double.MaxValue, x4?.Min() ?? double.MaxValue)));
            double xMax = Math.Max(x1.Max(), Math.Max(x2?.Max() ?? double.MinValue, Math.Max(x3?.Max() ?? double.MinValue, x4?.Max() ?? double.MinValue)));

            chart.ChartAreas[0].AxisX.Minimum = xMin;
            int numberOfDigits = (int)Math.Floor(Math.Log10(xMax) + 1);
            int rounder = (int)Math.Pow(10, numberOfDigits - 1);
            chart.ChartAreas[0].AxisX.Maximum = Math.Ceiling(xMax/ rounder) * rounder;

            // Configurazione delle etichette degli assi
            chart.ChartAreas[0].AxisX.Title = xLabel;
            chart.ChartAreas[0].AxisX.TitleFont = new Font("Arial", 13);
            chart.ChartAreas[0].AxisY.Title = yLabel;
            chart.ChartAreas[0].AxisY.TitleFont = new Font("Arial", 13);

            chart.ChartAreas[0].AxisX.MinorGrid.Enabled = true;
            chart.ChartAreas[0].AxisX.MinorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisY.MinorGrid.Enabled = true;
            chart.ChartAreas[0].AxisY.MinorGrid.LineColor = Color.LightGray;

            double Interval = Math.Ceiling((xMax - xMin) / rounder / 5) * rounder;

            chart.ChartAreas[0].AxisX.Interval = Interval;
            chart.ChartAreas[0].AxisX.MajorGrid.Interval = Interval;
            chart.ChartAreas[0].AxisX.MinorGrid.Interval = Interval / 5;

            // Configurazione delle etichette degli assi X per mostrare solo numeri interi
            chart.ChartAreas[0].AxisX.LabelStyle.Format = "0";

            // Configurazione delle dimensioni del grafico
            chart.Size = new Size(1920, 1080);
            Bitmap bmp = new Bitmap(chart.Width, chart.Height);
            chart.DrawToBitmap(bmp, new Rectangle(0, 0, chart.Width, chart.Height));

            chart.Dispose();
            return bmp;
        }

        public static Bitmap PlotCFL(double[] x, double[] firstDataSet, double[] secondDataSet, PictureBox pictureBox1)
        {
            Chart chart = new Chart
            {
                Size = new Size(pictureBox1.Width, pictureBox1.Height)
            };

            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "firstDataSet",
                Color = System.Drawing.Color.Blue,
                IsVisibleInLegend = true,
                IsXValueIndexed = false,
                ChartType = SeriesChartType.Line
            };


            for (int i = 0; i < x.Length; i++)
            {
                series1.Points.AddXY(x[i] * 1.944, firstDataSet[i] * 3.281);
            }

            chart.Series.Add(series1);

            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "SecondDataSet",
                Color = System.Drawing.Color.Red,
                IsVisibleInLegend = true,
                IsXValueIndexed = false,
                ChartType = SeriesChartType.Line
            };
            series2.BorderWidth = 2;
            series1.BorderWidth = 2;

            // Aggiungi i dati della seconda serie al grafico
            for (int i = 0; i < x.Length; i++)
            {
                series2.Points.AddXY(x[i] * 1.944, secondDataSet[i] * 3.281);
            }

            chart.Series.Add(series2);
            chart.ChartAreas.Add(new ChartArea());

            chart.ChartAreas[0].AxisX.Title = "V [kts]";
            chart.ChartAreas[0].AxisX.TitleFont = new Font("Arial", 13);
            chart.ChartAreas[0].AxisY.Title = "S [ft]";
            chart.ChartAreas[0].AxisY.TitleFont = new Font("Arial", 13);

            chart.ChartAreas[0].AxisX.LabelStyle.Format = "{0:0.0}";

            double xMin = x[0];
            double xMax = x[x.Length - 1]*1.944;

            chart.ChartAreas[0].AxisX.Minimum = xMin;
            int numberOfDigits = (int)Math.Floor(Math.Log10(xMax) + 1);
            int rounder = (int)Math.Pow(10, numberOfDigits - 1);
            chart.ChartAreas[0].AxisX.Maximum = Math.Ceiling(xMax / rounder) * rounder;

            chart.ChartAreas[0].AxisX.MinorGrid.Enabled = true;
            chart.ChartAreas[0].AxisX.MinorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisY.MinorGrid.Enabled = true;
            chart.ChartAreas[0].AxisY.MinorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisY.MinorGrid.Interval = 200;
            chart.ChartAreas[0].AxisX.Minimum = x[0] * 1.944;
            chart.ChartAreas[0].AxisX.Maximum = x[x.Length - 1] * 1.944;

            double Interval = Math.Ceiling((xMax - xMin) / rounder / 5) * rounder;

            chart.ChartAreas[0].AxisX.MinorGrid.Interval = Interval/5;
            chart.ChartAreas[0].AxisX.MajorGrid.Interval = Interval;
            chart.ChartAreas[0].AxisX.Interval = Interval;

            chart.Size = new Size(1920, 1080);
            Bitmap bmp = new Bitmap(chart.Width, chart.Height);
            chart.DrawToBitmap(bmp, new Rectangle(0, 0, chart.Width, chart.Height));

            chart.Dispose();
            return bmp;
        }
        public static void ReadInputFileTakeOff(string path, Form_TO formStart)
        {
            string[] lines = System.IO.File.ReadAllLines(path);

            foreach (string line in lines)
            {
                string[] parts = line.Split('=');
                string key = parts[0].Trim();

                if (key != "" && key[0] != '#' )
                {
                    string value = parts[1].Trim();

                    switch (key)
                    {
                        case "VarGlobal.input_data":
                            VarGlobal.input_data = bool.Parse(value);
                            break;
                        case "inputTimeStep.Text":
                            AnalysisData.TimeStep = double.Parse(value);
                            break;
                        case "inputS.Text":
                            AnalysisData.S = double.Parse(value);
                            break;
                        case "inputm.Text":
                            AnalysisData.M = double.Parse(value);
                            break;
                        case "inputAR.Text":
                            AnalysisData.AR = double.Parse(value);
                            break;
                        case "inputalpha.Text":
                            AnalysisData.AlphaWing = double.Parse(value);
                            break;
                        case "inputVrotation.Text":
                            AnalysisData.RotationSpeed = double.Parse(value);
                            break;
                        case "inputCLmaxcalib.Text":
                            AnalysisData.ClMaxCalib = double.Parse(value);
                            break;
                        case "inputmu.Text":
                            AnalysisData.MuRolling = double.Parse(value);
                            break;
                        case "inputh0.Text":
                            AnalysisData.H0 = double.Parse(value);
                            break;
                        case "inputdeltaISA.Text":
                            AnalysisData.DeltaISA = double.Parse(value);
                            break;
                        case "AnalysisData.BGround":
                            AnalysisData.BGround = double.Parse(value);
                            break;
                        case "AnalysisData.HGround":
                            AnalysisData.HGround = double.Parse(value);
                            break;
                        case "AnalysisData.IsGroundEffectActive":
                            AnalysisData.IsGroundEffectActive = bool.Parse(value);
                            break;
                        case "AnalysisData.ThrustReverseActive":
                            AnalysisData.ThrustReverseActive = bool.Parse(value);
                            break;
                        case "AnalysisData.Vlof/Vs":
                            AnalysisData.VlofVs = double.Parse(value);
                            break;
                        case "Engine.NumberOfEngines":
                            Engine.NumberOfEngines = int.Parse(value);
                            break;
                        case "Engine.T0_SingleEngine":
                            Engine.T0_SingleEngine = double.Parse(value);
                            break;
                        case "Engine.CustomDeck":
                            Engine.CustomDeck = bool.Parse(value);
                            break;
                        case "Engine.UnitMeasureHeight_TO":
                            Engine.umHeight_TO = value;
                            break;
                        case "Engine.Height_TO":
                            Engine.CustomHeight_TO = double.Parse(value);
                            break;
                        case "Engine.DISA_TO":
                            Engine.CustomDISA_TO = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue1_TO":
                            Engine.CustomMachValue1_TO = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue2_TO":
                            Engine.CustomMachValue2_TO = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue0_TO":
                            Engine.CustomThrustValue0_TO = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue1_TO":
                            Engine.CustomThrustValue1_TO = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue2_TO":
                            Engine.CustomThrustValue2_TO = double.Parse(value);
                            break;
                        case "Engine.UnitMeasureHeight_IDLE":
                            Engine.umHeight_IDLE = value;
                            break;
                        case "Engine.Height_IDLE":
                            Engine.CustomHeight_IDLE = double.Parse(value);
                            break;
                        case "Engine.DISA_IDLE":
                            Engine.CustomDISA_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue1_IDLE":
                            Engine.CustomMachValue1_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue2_IDLE":
                            Engine.CustomMachValue2_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue0_IDLE":
                            Engine.CustomThrustValue0_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue1_IDLE":
                            Engine.CustomThrustValue1_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue2_IDLE":
                            Engine.CustomThrustValue2_IDLE = double.Parse(value);
                            break;
                        case "Engine.UnitMeasureHeight_REV":
                            Engine.umHeight_REV = value;
                            break;
                        case "Engine.Height_REV":
                            Engine.CustomHeight_REV = double.Parse(value);
                            break;
                        case "Engine.DISA_REV":
                            Engine.CustomDISA_REV = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue1_REV":
                            Engine.CustomMachValue1_REV = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue2_REV":
                            Engine.CustomMachValue2_REV = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue0_REV":
                            Engine.CustomThrustValue0_REV = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue1_REV":
                            Engine.CustomThrustValue1_REV = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue2_REV":
                            Engine.CustomThrustValue2_REV = double.Parse(value);
                            break;
                        case "Aero.CLmax":
                            Aero.CLmax = double.Parse(value);
                            break;
                        case "Aero.CustomAero":
                            Aero.CustomAero = bool.Parse(value);
                            break;
                        case "Aero.CD0":
                            Aero.CD0 = double.Parse(value);
                            break;
                        case "Aero.Oswald":
                            Aero.Oswald = double.Parse(value);
                            break;
                        case "Aero.AlphaStar":
                            Aero.AlphaStar = double.Parse(value);
                            break;
                        case "Aero.AlphaStall":
                            Aero.AlphaStall = double.Parse(value);
                            break;
                        case "Aero.CLalpha":
                            Aero.CLalpha = double.Parse(value);
                            break;
                        case "Aero.CDLandingGear":
                            Aero.CDLandingGear = double.Parse(value);
                            break;
                        case "BrakingData.CDincrement":
                            BrakingData.CDincrement = double.Parse(value);
                            break;
                        case "BrakingData.KLiftDumpersOEI":
                            BrakingData.KLiftDumpersOEI = double.Parse(value);
                            break;
                        case "BrakingData.ThrustIncrementOEI":
                            BrakingData.ThrustIncrementOEI = double.Parse(value);
                            break;
                        case "BrakingData.ReactionTime":
                            BrakingData.ReactionTime = double.Parse(value);
                            break;
                        case "BrakingData.BrakeDelay":
                            BrakingData.BrakeDelay = double.Parse(value);
                            break;
                        case "BrakingData.MuInputMethod":
                            BrakingData.MuInputMethod = int.Parse(value);
                            break;
                        case "BrakingData.MuBraking":
                            BrakingData.MuBraking = double.Parse(value);
                            break;
                        case "BrakingData.DelayOfSpoilers":
                            BrakingData.DelayOfSpoilers = double.Parse(value);
                            break;
                        case "BrakingData.TimeToFullPressure":
                            BrakingData.TimeToFullPressure = double.Parse(value);
                            break;
                        case "BrakingData.NTOtoFailed":
                            BrakingData.NTOtoFailed = double.Parse(value);
                            break;
                        case "BrakingData.NTOtoGID":
                            BrakingData.NTOtoGID = double.Parse(value);
                            break;
                        case "BrakingData.PercentWeight":
                            BrakingData.PercentWeight = double.Parse(value);
                            break;
                    }
                }
                
            }

            formStart.inputTimeStep.Text = AnalysisData.TimeStep.ToString();
            formStart.inputS.Text = AnalysisData.S.ToString();
            formStart.inputm.Text = AnalysisData.M.ToString();
            formStart.inputAR.Text = AnalysisData.AR.ToString();
            formStart.inputalpha.Text = AnalysisData.AlphaWing.ToString();
            formStart.inputVrotation.Text = AnalysisData.RotationSpeed.ToString();
            formStart.inputmu.Text = AnalysisData.MuRolling.ToString();
            formStart.inputh0.Text = AnalysisData.H0.ToString();
            formStart.inputdeltaISA.Text = AnalysisData.DeltaISA.ToString();
            formStart.checkBox2.Checked = AnalysisData.IsGroundEffectActive;
            formStart.checkboxReverse.Checked = AnalysisData.ThrustReverseActive;
            formStart.inputVlofVs.Text = AnalysisData.VlofVs.ToString();

        }
        public static void ReadInputFileLanding(string path, Form_LG formStart)
        {
            string[] lines = System.IO.File.ReadAllLines(path);

            foreach (string line in lines)
            {
                string[] parts = line.Split('=');
                string key = parts[0].Trim();

                if (key != "" && key[0] != '#')
                {
                    string value = parts[1].Trim();

                    switch (key)
                    {
                        case "VarGlobal.input_data":
                            VarGlobal.input_data = bool.Parse(value);
                            break;
                        case "inputTimeStep.Text":
                            AnalysisData.TimeStep = double.Parse(value);
                            break;
                        case "inputS.Text":
                            AnalysisData.S = double.Parse(value);
                            break;
                        case "inputm.Text":
                            AnalysisData.M = double.Parse(value);
                            break;
                        case "inputAR.Text":
                            AnalysisData.AR = double.Parse(value);
                            break;
                        case "inputalpha.Text":
                            AnalysisData.AlphaWing = double.Parse(value);
                            break;
                        case "inputmu.Text":
                            AnalysisData.MuRolling = double.Parse(value);
                            break;
                        case "inputh0.Text":
                            AnalysisData.H0 = double.Parse(value);
                            break;
                        case "inputdeltaISA.Text":
                            AnalysisData.DeltaISA = double.Parse(value);
                            break;
                        case "AnalysisData.BGround":
                            AnalysisData.BGround = double.Parse(value);
                            break;
                        case "AnalysisData.HGround":
                            AnalysisData.HGround = double.Parse(value);
                            break;
                        case "AnalysisData.IsGroundEffectActive":
                            AnalysisData.IsGroundEffectActive = bool.Parse(value);
                            break;
                        // Engine
                        case "Engine.NumberOfEngines":
                            Engine.NumberOfEngines = int.Parse(value);
                            break;
                        case "Engine.T0_SingleEngine":
                            Engine.T0_SingleEngine = double.Parse(value);
                            break;
                        case "Engine.CustomDeck":
                            Engine.CustomDeck = bool.Parse(value);
                            break;
                        case "Engine.UnitMeasureHeight_TO":
                            Engine.umHeight_TO = value;
                            break;
                        case "Engine.Height_TO":
                            Engine.CustomHeight_TO = double.Parse(value);
                            break;
                        case "Engine.DISA_TO":
                            Engine.CustomDISA_TO = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue1_TO":
                            Engine.CustomMachValue1_TO = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue2_TO":
                            Engine.CustomMachValue2_TO = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue0_TO":
                            Engine.CustomThrustValue0_TO = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue1_TO":
                            Engine.CustomThrustValue1_TO = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue2_TO":
                            Engine.CustomThrustValue2_TO = double.Parse(value);
                            break;
                        case "Engine.UnitMeasureHeight_IDLE":
                            Engine.umHeight_IDLE = value;
                            break;
                        case "Engine.Height_IDLE":
                            Engine.CustomHeight_IDLE = double.Parse(value);
                            break;
                        case "Engine.DISA_IDLE":
                            Engine.CustomDISA_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue1_IDLE":
                            Engine.CustomMachValue1_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue2_IDLE":
                            Engine.CustomMachValue2_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue0_IDLE":
                            Engine.CustomThrustValue0_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue1_IDLE":
                            Engine.CustomThrustValue1_IDLE = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue2_IDLE":
                            Engine.CustomThrustValue2_IDLE = double.Parse(value);
                            break;
                        case "Engine.UnitMeasureHeight_REV":
                            Engine.umHeight_REV = value;
                            break;
                        case "Engine.Height_REV":
                            Engine.CustomHeight_REV = double.Parse(value);
                            break;
                        case "Engine.DISA_REV":
                            Engine.CustomDISA_REV = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue1_REV":
                            Engine.CustomMachValue1_REV = double.Parse(value);
                            break;
                        case "Engine.CustomMachValue2_REV":
                            Engine.CustomMachValue2_REV = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue0_REV":
                            Engine.CustomThrustValue0_REV = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue1_REV":
                            Engine.CustomThrustValue1_REV = double.Parse(value);
                            break;
                        case "Engine.CustomThrustValue2_REV":
                            Engine.CustomThrustValue2_REV = double.Parse(value);
                            break;
                        // Aero
                        case "Aero.CLmax":
                            Aero.CLmax = double.Parse(value);
                            break;
                        case "Aero.CustomAero":
                            Aero.CustomAero = bool.Parse(value);
                            break;
                        case "Aero.CD0":
                            Aero.CD0 = double.Parse(value);
                            break;
                        case "Aero.Oswald":
                            Aero.Oswald = double.Parse(value);
                            break;
                        case "Aero.AlphaStar":
                            Aero.AlphaStar = double.Parse(value);
                            break;
                        case "Aero.AlphaStall":
                            Aero.AlphaStall = double.Parse(value);
                            break;
                        case "Aero.CLalpha":
                            Aero.CLalpha = double.Parse(value);
                            break;
                        // Braking
                        case "BrakingData.KLiftDumpersOEI":
                            BrakingData.KLiftDumpersOEI = double.Parse(value);
                            break;
                        case "BrakingData.BrakeDelay":
                            BrakingData.BrakeDelay = double.Parse(value);
                            break;
                        case "BrakingData.MuInputMethod":
                            BrakingData.MuInputMethod = int.Parse(value);
                            break;
                        case "BrakingData.MuBraking":
                            BrakingData.MuBraking = double.Parse(value);
                            break;
                        case "BrakingData.DelayOfSpoilers":
                            BrakingData.DelayOfSpoilers = double.Parse(value);
                            break;
                        case "BrakingData.TimeToFullPressure":
                            BrakingData.TimeToFullPressure = double.Parse(value);
                            break;
                        case "BrakingData.PercentWeight":
                            BrakingData.PercentWeight = double.Parse(value);
                            break;
                        //Landing set
                        case "AnalysisData.Vapp/Vs":
                            AnalysisData.VappVs = double.Parse(value);
                            break;
                        case "AnalysisData.GammaApp":
                            AnalysisData.GammaApp = double.Parse(value);
                            break;
                        case "AnalysisData.StartingHeight":
                            AnalysisData.StartingHeight = double.Parse(value);
                            break;
                        case "AnalysisData.FlareHeight":
                            AnalysisData.FlareHeight = double.Parse(value);
                            break;
                        case "AnalysisData.OmegaFlare":
                            AnalysisData.OmegaFlare = double.Parse(value);
                            break;
                        case "AnalysisData.OmegaTD":
                            AnalysisData.OmegaTD = double.Parse(value);
                            break;
                        case "AnalysisData.ThrustReverseActive":
                            AnalysisData.ThrustReverseActive = bool.Parse(value);
                            break;
                    }
                }
            }

            formStart.inputTimeStep.Text = AnalysisData.TimeStep.ToString();
            formStart.inputS.Text = AnalysisData.S.ToString();
            formStart.inputm.Text = AnalysisData.M.ToString();
            formStart.inputAR.Text = AnalysisData.AR.ToString();
            formStart.inputalpha.Text = AnalysisData.AlphaWing.ToString();
            formStart.inputmurolling.Text = AnalysisData.MuRolling.ToString();
            formStart.inputh0.Text = AnalysisData.H0.ToString();
            formStart.inputdeltaISA.Text = AnalysisData.DeltaISA.ToString();
            formStart.checkBox2.Checked = AnalysisData.IsGroundEffectActive;
            formStart.checkboxReverse.Checked = AnalysisData.ThrustReverseActive;
        }
        public static void WriteInputFileTakeOff(string path)
        {
            // Crea una lista per contenere le linee del file
            List<string> lines = new List<string>();

            // Aggiungi ogni comando alla lista
            lines.Add("VarGlobal.input_data = " + VarGlobal.input_data.ToString());
            lines.Add("inputTimeStep.Text = " + AnalysisData.TimeStep.ToString());
            lines.Add("inputS.Text = " + AnalysisData.S);
            lines.Add("inputm.Text = " + AnalysisData.M);
            lines.Add("inputAR.Text = " + AnalysisData.AR);
            lines.Add("inputalpha.Text = " + AnalysisData.AlphaWing);
            lines.Add("inputVrotation.Text = " + AnalysisData.RotationSpeed);
            lines.Add("inputmu.Text = " + AnalysisData.MuRolling);
            lines.Add("inputh0.Text = " + AnalysisData.H0);
            lines.Add("inputdeltaISA.Text = " + AnalysisData.DeltaISA);
            lines.Add("AnalysisData.IsGroundEffectActive = " + AnalysisData.IsGroundEffectActive.ToString());
            lines.Add("AnalysisData.ThrustReverseActive = " + AnalysisData.ThrustReverseActive.ToString());
            lines.Add("AnalysisData.BGround = " + AnalysisData.BGround.ToString());
            lines.Add("AnalysisData.HGround = " + AnalysisData.HGround.ToString());
            lines.Add("AnalysisData.Vlof/Vs = " + AnalysisData.VlofVs.ToString());
            lines.Add("");
            lines.Add("");
            lines.Add("========================================= SEZIONE MOTORE =========================================");
            lines.Add("# INPUT SEMPLIFICATO: LA SPINTA E' MODELLATA SECONDO L'ANDAMENTO DELL'AE2100D2");
            lines.Add("# INSERIRE NUMERO MOTORI E SPINTA MONOMOTORE A PUNTO FISSO ISA SEA LEVEL");
            lines.Add("Engine.NumberOfEngines = " + Engine.NumberOfEngines.ToString());
            lines.Add("Engine.T0_SingleEngine = " + Engine.T0_SingleEngine.ToString());
            lines.Add("");
            lines.Add("# LETTO IN INPUT SOLAMENTE SE Engine.CustomDeck = true; inoltre, Engine.T0_SingleEngine viene ingnorato poiché calcolato.");
            lines.Add("# SPECIFICARE QUOTA E DELTA ISA DEL VALORE DI INPUT INSERITO");
            lines.Add("Engine.CustomDeck = " + Engine.CustomDeck.ToString());
            lines.Add("Engine.UnitMeasureHeight_TO = " + Engine.umHeight_TO.ToString());
            lines.Add("Engine.Height_TO = " + Engine.CustomHeight_TO.ToString());
            lines.Add("Engine.DISA_TO = " + Engine.CustomDISA_TO.ToString());
            lines.Add("Engine.CustomMachValue1_TO = " + Engine.CustomMachValue1_TO.ToString());
            lines.Add("Engine.CustomMachValue2_TO = " + Engine.CustomMachValue2_TO.ToString());
            lines.Add("Engine.CustomThrustValue0_TO = " + Engine.CustomThrustValue0_TO.ToString());
            lines.Add("Engine.CustomThrustValue1_TO = " + Engine.CustomThrustValue1_TO.ToString());
            lines.Add("Engine.CustomThrustValue2_TO = " + Engine.CustomThrustValue2_TO.ToString());
            lines.Add("Engine.UnitMeasureHeight_IDLE = " + Engine.umHeight_IDLE.ToString());
            lines.Add("Engine.Height_IDLE = " + Engine.CustomHeight_IDLE.ToString());
            lines.Add("Engine.DISA_IDLE = " + Engine.CustomDISA_IDLE.ToString());
            lines.Add("Engine.CustomMachValue1_IDLE = " + Engine.CustomMachValue1_IDLE.ToString());
            lines.Add("Engine.CustomMachValue2_IDLE = " + Engine.CustomMachValue2_IDLE.ToString());
            lines.Add("Engine.CustomThrustValue0_IDLE = " + Engine.CustomThrustValue0_IDLE.ToString());
            lines.Add("Engine.CustomThrustValue1_IDLE = " + Engine.CustomThrustValue1_IDLE.ToString());
            lines.Add("Engine.CustomThrustValue2_IDLE = " + Engine.CustomThrustValue2_IDLE.ToString());
            lines.Add("Engine.UnitMeasureHeight_REV = " + Engine.umHeight_REV.ToString());
            lines.Add("Engine.Height_REV = " + Engine.CustomHeight_REV.ToString());
            lines.Add("Engine.DISA_REV = " + Engine.CustomDISA_REV.ToString());
            lines.Add("Engine.CustomMachValue1_REV = " + Engine.CustomMachValue1_REV.ToString());
            lines.Add("Engine.CustomMachValue2_REV = " + Engine.CustomMachValue2_REV.ToString());
            lines.Add("Engine.CustomThrustValue0_REV = " + Engine.CustomThrustValue0_REV.ToString());
            lines.Add("Engine.CustomThrustValue1_REV = " + Engine.CustomThrustValue1_REV.ToString());
            lines.Add("Engine.CustomThrustValue2_REV = " + Engine.CustomThrustValue2_REV.ToString());
            lines.Add("==================================================================================================");
            lines.Add("");
            lines.Add("");
            lines.Add("====================================== SEZIONE AERODINAMICA ======================================");
            lines.Add("# INPUT SEMPLIFICATO. SI FORNISCE SOLO IL CLmax");
            lines.Add("Aero.CLmax = " + Aero.CLmax.ToString());
            lines.Add("Aero.CD0 = " + Aero.CD0.ToString());
            lines.Add("Aero.Oswald = " + Aero.Oswald.ToString());
            lines.Add("Aero.CDLandingGear = " + Aero.CDLandingGear.ToString());
            lines.Add("");
            lines.Add("# INPUT DETTAGLIATO. LETTO IN INPUT SOLAMENTE SE Aero.CustomAero = true");
            lines.Add("Aero.CustomAero = " + Aero.CustomAero.ToString());
            lines.Add("Aero.AlphaStar = " + Aero.AlphaStar.ToString());
            lines.Add("Aero.AlphaStall = " + Aero.AlphaStall.ToString());
            lines.Add("Aero.CLalpha = " + Aero.CLalpha.ToString());
            lines.Add("==================================================================================================");
            lines.Add("");
            lines.Add("");
            lines.Add("======================================== SEZIONE BRAKING =========================================");
            lines.Add("BrakingData.CDincrement = " + BrakingData.CDincrement);
            lines.Add("BrakingData.ReactionTime = " + BrakingData.ReactionTime);
            lines.Add("BrakingData.BrakeDelay = " + BrakingData.BrakeDelay);
            lines.Add("BrakingData.KLiftDumpersOEI = " + BrakingData.KLiftDumpersOEI.ToString());
            lines.Add("BrakingData.ThrustIncrementOEI = " + BrakingData.ThrustIncrementOEI.ToString());
            lines.Add("BrakingData.MuInputMethod = " + BrakingData.MuInputMethod.ToString());
            lines.Add("BrakingData.MuBraking = " + BrakingData.MuBraking.ToString());
            lines.Add("BrakingData.NTOtoGID = " + BrakingData.NTOtoGID.ToString());
            lines.Add("BrakingData.DelayOfSpoilers = " + BrakingData.DelayOfSpoilers.ToString());
            lines.Add("BrakingData.TimeToFullPressure = " + BrakingData.TimeToFullPressure.ToString());
            lines.Add("BrakingData.NTOtoFailed = " + BrakingData.NTOtoFailed.ToString());
            lines.Add("BrakingData.PercentWeight = " + BrakingData.PercentWeight.ToString());
            lines.Add("==================================================================================================");

            // Scrivi le linee nel file
            System.IO.File.WriteAllLines(path, lines);
        }
        public static void WriteInputFileLanding(string path)
        {
            // Crea una lista per contenere le linee del file
            List<string> lines = new List<string>();

            // Aggiungi ogni comando alla lista
            lines.Add("VarGlobal.input_data = " + VarGlobal.input_data.ToString());
            lines.Add("inputTimeStep.Text = " + AnalysisData.TimeStep.ToString());
            lines.Add("inputS.Text = " + AnalysisData.S);
            lines.Add("inputm.Text = " + AnalysisData.M);
            lines.Add("inputAR.Text = " + AnalysisData.AR);
            lines.Add("inputalpha.Text = " + AnalysisData.AlphaWing);
            lines.Add("inputmu.Text = " + AnalysisData.MuRolling);
            lines.Add("inputh0.Text = " + AnalysisData.H0);
            lines.Add("inputdeltaISA.Text = " + AnalysisData.DeltaISA);
            lines.Add("AnalysisData.IsGroundEffectActive = " + AnalysisData.IsGroundEffectActive.ToString());
            lines.Add("AnalysisData.BGround = " + AnalysisData.BGround.ToString());
            lines.Add("AnalysisData.HGround = " + AnalysisData.HGround.ToString());
            lines.Add("AnalysisData.Vapp/Vs = " + AnalysisData.VappVs.ToString());
            lines.Add("AnalysisData.GammaApp = " + AnalysisData.GammaApp.ToString());
            lines.Add("AnalysisData.StartingHeight = " + AnalysisData.StartingHeight.ToString());
            lines.Add("AnalysisData.FlareHeight = " + AnalysisData.FlareHeight.ToString());
            lines.Add("AnalysisData.OmegaFlare = " + AnalysisData.OmegaFlare.ToString());
            lines.Add("AnalysisData.OmegaTD = " + AnalysisData.OmegaTD.ToString());
            lines.Add("AnalysisData.ThrustReverseActive = " + AnalysisData.ThrustReverseActive.ToString());
            lines.Add("");
            lines.Add("");
            lines.Add("========================================= SEZIONE MOTORE =========================================");
            lines.Add("# INPUT SEMPLIFICATO: LA SPINTA E' MODELLATA SECONDO L'ANDAMENTO DELL'AE2100D2");
            lines.Add("# INSERIRE NUMERO MOTORI E SPINTA MONOMOTORE A PUNTO FISSO ISA SEA LEVEL");
            lines.Add("Engine.NumberOfEngines = " + Engine.NumberOfEngines.ToString());
            lines.Add("Engine.T0_SingleEngine = " + Engine.T0_SingleEngine.ToString());
            lines.Add("");
            lines.Add("# LETTO IN INPUT SOLAMENTE SE Engine.CustomDeck = true; inoltre, Engine.T0_SingleEngine viene ingnorato poiché calcolato.");
            lines.Add("# SPECIFICARE QUOTA E DELTA ISA DEL VALORE DI INPUT INSERITO");
            lines.Add("Engine.CustomDeck = " + Engine.CustomDeck.ToString());
            lines.Add("Engine.UnitMeasureHeight_TO = " + Engine.umHeight_TO.ToString());
            lines.Add("Engine.Height_TO = " + Engine.CustomHeight_TO.ToString());
            lines.Add("Engine.DISA_TO = " + Engine.CustomDISA_TO.ToString());
            lines.Add("Engine.CustomMachValue1_TO = " + Engine.CustomMachValue1_TO.ToString());
            lines.Add("Engine.CustomMachValue2_TO = " + Engine.CustomMachValue2_TO.ToString());
            lines.Add("Engine.CustomThrustValue0_TO = " + Engine.CustomThrustValue0_TO.ToString());
            lines.Add("Engine.CustomThrustValue1_TO = " + Engine.CustomThrustValue1_TO.ToString());
            lines.Add("Engine.CustomThrustValue2_TO = " + Engine.CustomThrustValue2_TO.ToString());
            lines.Add("Engine.UnitMeasureHeight_IDLE = " + Engine.umHeight_IDLE.ToString());
            lines.Add("Engine.Height_IDLE = " + Engine.CustomHeight_IDLE.ToString());
            lines.Add("Engine.DISA_IDLE = " + Engine.CustomDISA_IDLE.ToString());
            lines.Add("Engine.CustomMachValue1_IDLE = " + Engine.CustomMachValue1_IDLE.ToString());
            lines.Add("Engine.CustomMachValue2_IDLE = " + Engine.CustomMachValue2_IDLE.ToString());
            lines.Add("Engine.CustomThrustValue0_IDLE = " + Engine.CustomThrustValue0_IDLE.ToString());
            lines.Add("Engine.CustomThrustValue1_IDLE = " + Engine.CustomThrustValue1_IDLE.ToString());
            lines.Add("Engine.CustomThrustValue2_IDLE = " + Engine.CustomThrustValue2_IDLE.ToString());
            lines.Add("Engine.UnitMeasureHeight_REV = " + Engine.umHeight_REV.ToString());
            lines.Add("Engine.Height_REV = " + Engine.CustomHeight_REV.ToString());
            lines.Add("Engine.DISA_REV = " + Engine.CustomDISA_REV.ToString());
            lines.Add("Engine.CustomMachValue1_REV = " + Engine.CustomMachValue1_REV.ToString());
            lines.Add("Engine.CustomMachValue2_REV = " + Engine.CustomMachValue2_REV.ToString());
            lines.Add("Engine.CustomThrustValue0_REV = " + Engine.CustomThrustValue0_REV.ToString());
            lines.Add("Engine.CustomThrustValue1_REV = " + Engine.CustomThrustValue1_REV.ToString());
            lines.Add("Engine.CustomThrustValue2_REV = " + Engine.CustomThrustValue2_REV.ToString());
            lines.Add("==================================================================================================");
            lines.Add("");
            lines.Add("");
            lines.Add("====================================== SEZIONE AERODINAMICA ======================================");
            lines.Add("# INPUT SEMPLIFICATO. SI FORNISCE SOLO IL CLmax");
            lines.Add("Aero.CLmax = " + Aero.CLmax.ToString());
            lines.Add("");
            lines.Add("# INPUT DETTAGLIATO. LETTO IN INPUT SOLAMENTE SE Aero.CustomAero = true");
            lines.Add("Aero.CustomAero = " + Aero.CustomAero.ToString());
            lines.Add("Aero.CD0 = " + Aero.CD0.ToString());
            lines.Add("Aero.Oswald = " + Aero.Oswald.ToString());
            lines.Add("Aero.AlphaStar = " + Aero.AlphaStar.ToString());
            lines.Add("Aero.AlphaStall = " + Aero.AlphaStall.ToString());
            lines.Add("Aero.CLalpha = " + Aero.CLalpha.ToString());
            lines.Add("==================================================================================================");
            lines.Add("");
            lines.Add("");
            lines.Add("======================================== SEZIONE BRAKING =========================================");
            lines.Add("BrakingData.BrakeDelay = " + BrakingData.BrakeDelay);
            lines.Add("BrakingData.KLiftDumpersOEI = " + BrakingData.KLiftDumpersOEI.ToString());
            lines.Add("BrakingData.MuInputMethod = " + BrakingData.MuInputMethod.ToString());
            lines.Add("BrakingData.MuBraking = " + BrakingData.MuBraking.ToString());
            lines.Add("BrakingData.DelayOfSpoilers = " + BrakingData.DelayOfSpoilers.ToString());
            lines.Add("BrakingData.TimeToFullPressure = " + BrakingData.TimeToFullPressure.ToString());
            lines.Add("BrakingData.PercentWeight = " + BrakingData.PercentWeight.ToString());
            lines.Add("==================================================================================================");


            // Scrivi le linee nel file
            System.IO.File.WriteAllLines(path, lines);
        }
    }
}
