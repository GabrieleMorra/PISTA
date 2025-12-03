// BSD 3-Clause License
// Copyright (c) 2025, PhD Gabriele Morra
// All rights reserved.
//
// Redistribution and use are permitted under specific conditions. See LICENSE.txt for details.


using System;
using MathNet.Numerics;
using MathNet.Numerics.Interpolation;
using System.Linq;


namespace PISTA
{
    public class MathMethods
    {
        public static double Interp1(double[] x, double[] y, double xi)
        {
            if (x.Length != y.Length)
            {
                throw new ArgumentException("x and y must be the same length.");
            }

            // Crea una funzione di interpolazione dai tuoi dati
            var Interp = CubicSpline.InterpolateAkima(x, y);
            double yi = Interp.Interpolate(xi);

            return yi;

        }
        public static double Interp2(double[] x, double[] y, double[,] Matrix, double xp, double yp)
        {
            double[] ValuesAlongX = new double[Matrix.GetLength(0)];

            for (int i = 0; i < Matrix.GetLength(0); i++)
            {
                double[] ValuesAlongY = new double[Matrix.GetLength(1)];

                for (int j = 0; j < Matrix.GetLength(1); j++)
                {
                    ValuesAlongY[j] = Matrix[i, j];
                }

                var InterpY = CubicSpline.InterpolateAkima(y, ValuesAlongY);
                ValuesAlongX[i] = InterpY.Interpolate(yp);
            }

            CubicSpline InterpX = CubicSpline.InterpolateAkima(x, ValuesAlongX);
            double Value = InterpX.Interpolate(xp);

            return Value;
        }
        public static double Interp3(double[] x, double[] y, double[] z, double[,,] Matrix, double xp, double yp, double zp)
        {
            double[,] ValuesAlongXY = new double[Matrix.GetLength(0), Matrix.GetLength(1)];

            for (int i = 0; i < Matrix.GetLength(0); i++)
            {
                for (int j = 0; j < Matrix.GetLength(1); j++)
                {
                    double[] ValuesAlongZ = new double[Matrix.GetLength(2)];

                    for (int k = 0; k < Matrix.GetLength(2); k++)
                    {
                        ValuesAlongZ[k] = Matrix[i, j, k];
                    }

                    var InterpZ = CubicSpline.InterpolateAkima(z, ValuesAlongZ);
                    ValuesAlongXY[i, j] = InterpZ.Interpolate(zp);
                }
            }

            double Value = Interp2(x, y, ValuesAlongXY, xp, yp);

            return Value;
        }
        public static double FindZero(double[] x, double[] y, double tolerance)
        {
            var cubicSpline = CubicSpline.InterpolateAkima(x, y);

            // Trova la radice della funzione interpolata
            double root = FindRoots.OfFunction(cubicSpline.Interpolate, x.Min(), x.Max(), tolerance, 1000);

            return root;
        }
    }
}
