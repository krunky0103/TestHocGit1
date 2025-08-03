
    internal class Triangle
    {
        private int A { get;  }
        private int B { get;  }
        private int C { get; }
        internal Triangle(int a, int b, int c)
        {
            A = a;
            B = b;
            C = c;
        }
       
        internal string Verify()
        {
            if (A <= 0 || B <= 0 || C <= 0 || A + B <= C || A + C <= B || B + C <= A)
            {
                return "Not a triangle";
            }
            else if (A == B && B == C)
            {
                return "Equilateral";
            }
            else if (A == B || B == C || A == C)
            {
                return "Isosceles";
            }
            else
            {
                return "Scalene";
            }

        }

    }



