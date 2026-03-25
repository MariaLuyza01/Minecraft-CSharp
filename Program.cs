using System.Drawing;
using TheGarden;

Console.WriteLine("Desafio 08 - Minecraft");

var garden = new Garden();
garden.ChangeColor(Color.ForestGreen);

//Registrar os tipos
garden.Add("pig", Color.Pink);
garden.Add("mine", Color.DarkGray);
garden.Add("player", Color.Blue);
garden.Add("armoredplayer", Color.Cyan);
garden.Add("crepper", Color.Green);
garden.Add("zumbi", Color.Purple);

//Adicionar entidades no mapa
garden.AddRandom("pig", Color.Pink, 40);
garden.AddRandom("mine", Color.DarkGray, 10);
garden.AddRandom("player", Color.Blue, 10);
garden.AddRandom("crepper", Color.Green, 20);
garden.AddRandom("zumbi", Color.Purple, 20);

//inicia a simulação
garden.Run();

//Classe porco
public class Pig
{
    public void Act(Gardenkeeper keeper)
    {
        //Porco andar aleatoriamente
        keeper.Move(
            Random.Shared.Next(-1, 2),
            Random.Shared.Next(-1, 2)
        );
    }
}

//Clase mina
public class Mine
{
    public void Act(Gardenkeeper keeper)
    {
        //mina fica parada e nao faz nada
    }
}

//Classe player
public class Player
{
    public int Hunger {get; set; } = 20;

    public void Act(Gardenkeeper keeper)
    {
        Hunger --;
        //Se a fome chegar a zero player morre
        if (Hunger <= 0){
            keeper.KillMe();
            return;
        }

        //Se houver porco por perto, tenta matar para recuperar a fome
        if (keeper.CountNeighborhood("pig", 1) > 0)
        {
          bool killed = keeper.KillEntityOnNeighborhood("pig", 1);
          if (killed)
          {
            Hunger += 10;
            if(Hunger > 20)
            {
                Hunger = 20;
            }
            keeper.ChangeColor(Color.Blue);
            return;
          }
        }

        //Se estiver com fome, perseguir o porco
        if (Hunger < 15 && keeper.CountNeighborhood("pig", 5) > 0)
        {
            keeper.MoveToNext("pig", 1, 5, 1); //Comportamento de caçador
        } else {
            keeper.Move(
                //-1 -> esquerda para baixo
                //0 -> parado
                //1 -> direita para cima
                Random.Shared.Next(-1, 2),
                Random.Shared.Next(-1, 2)
            );
        }

        //Se encontrar mina proxima, vira player com armadura
        if (keeper.CountNeighborhood("mine", 1) > 0)
        {
            keeper.CreateEntityOnNeighborhood("armoredplayer", 0, 0);
            keeper.KillMe();
            return;
        }

        //Muda de cor quando sentir fome
        if (Hunger < 8)
        {
            keeper.ChangeColor(Color.LightBlue);
        } 
        else 
        {
            keeper.ChangeColor(Color.Blue);

        }
        
    }
}

public class armoredplayer
{
public int Hunger {get; set; } = 20;
public void Act(Gardenkeeper keeper)
    {
        Hunger --;
        //Se a fome chegar a zero player morre
        if (Hunger <= 0){
            keeper.KillMe();
            return;
        }

        //Se houver porco por perto, tenta matar para recuperar a fome
        if (keeper.CountNeighborhood("pig", 1) > 0)
        {
          bool killed = keeper.KillEntityOnNeighborhood("pig", 1);
          if (killed)
          {
            Hunger += 10;
            if(Hunger > 20)
            {
                Hunger = 20;
            }
            keeper.ChangeColor(Color.Cyan);
            return;
          }
        }

        //Se estiver com fome, perseguir o porco
        if (Hunger < 15 && keeper.CountNeighborhood("pig", 5) > 0)
        {
            keeper.MoveToNext("pig", 1, 5, 1); //Comportamento de caçador
        } else {
            keeper.Move(
                //-1 -> esquerda para baixo
                //0 -> parado
                //1 -> direita para cima
                Random.Shared.Next(-1, 2),
                Random.Shared.Next(-1, 2)
            );
        }

        //Muda de cor quando sentir fome
        if (Hunger < 8)
        {
            keeper.ChangeColor(Color.LightCyan);
        } 
        else 
        {
            keeper.ChangeColor(Color.Cyan);

        }
        
    }
}

public class Crepper
{
    public int ExplosionTimer {get; set; } = 0;

    public void Act(Gardenkeeper keeper)
    {
        //Se houver armored player proximo, prioriza ele
        if (keeper.CountNeighborhood("amoredplayer", 5) > 0)
        {
            keeper.MoveToNext("amoredplayer", 1, 5, 1);
        }
        else if (keeper.CountNeighborhood("player", 5) > 0)
        {
            keeper.MoveToNext("amoredplayer", 1, 5, 1);
        }
        else
        {
            keeper.Move(
                Random.Shared.Next(-1, 2),
                Random.Shared.Next(-1, 2)
            );
        }

        //inicio da explosao
        if (keeper.CountNeighborhood("player", 1) > 0 || keeper.CountNeighborhood("amoredplayer", 1) > 0 )
        {
            
            //gatilho da explosao
            if (ExplosionTimer == 0)
            {
                ExplosionTimer = 5;
            }
        }

        if (ExplosionTimer > 0)
        {
            ExplosionTimer --;
            keeper.ChangeColor(Color.OrangeRed);
        }
        else 
        {
            keeper.ChangeColor(Color.Green);
        }

        //Explosao
        if (ExplosionTimer == 0 && (keeper.CountNeighborhood("player", 1) > 0 || keeper.CountNeighborhood("amoredplayer", 1) > 0))
        {
            //se for um player normal -> mata
            keeper.KillEntityOnNeighborhood("player", 1);

            //se for um amoredplayer -> volta a ser um player normal
            bool hitArmor = keeper.KillEntityOnNeighborhood("armoredplayer", 1);
            if (hitArmor){
                keeper.CreateEntityOnNeighborhood("player", 1);
            }

            //Crepper morre ao explodir
            keeper.KillMe();
        }
    }
}

public class Zumbi
{
    public void Act(Gardenkeeper keeper)
    {
        //Se houver armored player proximo, prioriza ele
        if (keeper.CountNeighborhood("amoredplayer", 5) > 0)
        {
            keeper.MoveToNext("amoredplayer", 1, 5, 1);
        }
        else if (keeper.CountNeighborhood("player", 5) > 0)
        {
            keeper.MoveToNext("amoredplayer", 1, 5, 1);
        }
        else
        {
            keeper.Move(
                Random.Shared.Next(-1, 2),
                Random.Shared.Next(-1, 2)
            );
        }


        if(keeper.CountNeighborhood("player", 1) > 0 || keeper.CountNeighborhood("amoredplayer", 1) > 0)
        {
            //se for um player normal -> mata
            keeper.KillEntityOnNeighborhood("player", 1);

            //se for um amoredplayer -> volta a ser um player normal
            bool hitArmor = keeper.KillEntityOnNeighborhood("armoredplayer", 1);
            if (hitArmor){
                keeper.CreateEntityOnNeighborhood("player", 1);
            }

            //Crepper morre ao explodir
            keeper.KillMe();
        }



}
}