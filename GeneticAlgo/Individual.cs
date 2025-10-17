namespace GeneticAlgorithm;

public abstract class Individual
{
    protected double fitness = -1;
    public double Fitness
    {
        get
        {
            return fitness;
        }
    }

    internal List<IGene> genome;

    internal abstract void Mutate();

    internal abstract double Evaluate();

    public override string ToString()
    {
        string gen = fitness + " : ";
        gen += string.Join(" - ", genome);
        return gen;
    }
}

