namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = {"Sword", "Bread", "Health Potion", "Shield"};
        int[] itemQuantities = {1, 11, 6, 2};
        int[] itemValues = {25, 7, 15, 20};
        for (int i = 0; i < itemNames.Length; i++)
        {
            if (itemQuantities[i] > 1)
            {
                Console.Write($"{itemQuantities[i]} {itemNames[i]}s, ");
            }
            else
            {
                Console.Write($"{itemQuantities[i]} {itemNames[i]}, ");
            }
        }
        Console.WriteLine(" ");



        int allItems = 0;
        for (int i = 0;i < itemQuantities.Length; i++)
        {
            allItems += itemQuantities[i];
        }
        Console.WriteLine($"You have [{allItems}] items.");
        Console.WriteLine(" ");



        int inventoryValue = 0;
        for (int i = 0; i < itemValues.Length; i++)
        {
            inventoryValue += itemQuantities[i] * itemValues[i];
        }
        Console.WriteLine($"Your whole inventory could sell for [${inventoryValue}]");
        Console.WriteLine(" ");



        int bestItemValue = 0;
        for (int i = 0; i < itemQuantities.Length; i++)
        {
            if ((itemValues[i] > itemValues[bestItemValue]))
            {
                bestItemValue = i;
            }
        }
        Console.WriteLine($"Your most valuable item is [{itemNames[bestItemValue]}], with a value of [${itemValues[bestItemValue]}]");
    }
}