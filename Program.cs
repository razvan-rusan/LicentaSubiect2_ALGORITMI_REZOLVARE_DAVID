void A(int v, int n, int k, bool[] b, int[] s, int nrp, int nri)
{
    if (v >= n)
    {
        if (nrp == nri)
        {
            for (int i=0; i<k; i++)
            {
                Console.Write(s[i] + " ");
            }
            Console.WriteLine();
        }
    } else
    {
        if (v % 2 == 0) nrp++;
        else nri++;
        for (int i=0; i<k; i++)
        {
            if (!b[i])
            {
                b[i] = true;
                s[v-1] = i + 1;
                A(v + 1, n, k, b, s, nrp, nri);
                b[i] = false;
            }
        }
    }
}

void A2(int v, int n, int k, bool[] b, int[] s, int nrp, int nri)
{
    if (v >= n)
    {
        if (nrp == nri)
        {
            for (int i = 0; i < k; i++)
            {
                Console.Write(s[i] + " ");
            }
            Console.WriteLine();
        }
    }
    else
    {
        for (int i = 0; i < n; i++)
        {
            if (!b[i])
            {
                b[i] = true;
                s[v - 1] = i + 1;
                if ((i + 1) % 2 == 0) A2(v + 1, n, k, b, s, nrp+1, nri);
                else A2(v + 1, n, k, b, s, nrp, nri+1);
                b[i] = false;
            }
        }
    }
}

// Exemplu corectat (conceptul)
//A2(int v, int n, int k, bool[] b, int[] s, int nrp, int nri)
void A3(int v, int n, int k, bool[] b, int[] s, int nrp, int nri)
{
    if (v == k)
    {
        if (nrp == nri)
        {
            for (int i=0; i<k; i++)
            {
                Console.Write(s[i] + " ");
            }
            Console.WriteLine();
        }
        return;
    }

    for (int i = 0; i < n; i++)
    {
        if (!b[i])
        {
            int valoare = i + 1;
            b[i] = true;
            s[v] = valoare;

            // Incrementezi paritatea bazat pe valoarea aleasă
            if (valoare % 2 == 0)
                A3(v + 1, n, k, b, s, nrp + 1, nri);
            else
                A3(v + 1, n, k, b, s, nrp, nri + 1);

            b[i] = false;
        }
    }
}

// 7 luate cate 4
//  1 2 3 4
//  2 3 4 1
//  7 3 4 1

// n luate cate k
// k -> 
// k ++

int n = int.Parse(Console.ReadLine());
int k = int.Parse(Console.ReadLine());
//A2(1, n, k, new bool[n], new int[n], 0, 0);
//A3(1, k, new int[n], n, new bool[n], 0, 0);