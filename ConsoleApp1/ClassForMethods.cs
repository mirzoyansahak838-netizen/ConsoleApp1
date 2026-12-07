namespace ConsoleApp1;
public  delegate Enemy? TargetPicker(Enemy[] inRange);
public  delegate void Logger(string line);


public class ClassForMethods
{

   public static  Position[] FindPath(char[,] map)
    {
        int p=1;
        int currentRow, currentCol, prevRow, prevCol;
        Position temp = new Position();
        int count = 0;
        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                if (map[i, j] == '#')
                    count++;
                if (map[i, j] == 'S')
                   temp = new Position(i, j);
            }
        }
        Position[] answer = new Position[count+2];
        answer[0] = temp;
        prevRow = currentRow = answer[0].Row; prevCol = currentCol = answer[0].Col;
       while(true)
       {
           if (currentRow < map.GetLength(0)-1 && (map[currentRow + 1, currentCol] == '#' ||  map[currentRow + 1, currentCol] == 'B') && (currentRow + 1 != prevRow || currentCol != prevCol))
           {
               if (map[currentRow + 1, currentCol] == 'B')
               {
                   prevRow = currentRow; prevCol = currentCol;
                   answer[p++] = new Position(++currentRow, currentCol);
                   break;
               }
               else
               {
                   prevRow = currentRow; prevCol = currentCol;
                   answer[p++] = new Position(++currentRow, currentCol);
               }
           }

           else if (currentRow > 0 && (map[currentRow - 1, currentCol] == '#' || map[currentRow - 1, currentCol] == 'B')&& (currentRow - 1 != prevRow || currentCol != prevCol))
           {
               if (map[currentRow - 1, currentCol] == 'B')
               {
                   prevRow = currentRow; prevCol = currentCol;
                   answer[p++] = new Position(--currentRow, currentCol);
                   break;
               }
               else
               {
                   prevRow = currentRow; prevCol = currentCol;
                   answer[p++] = new Position(--currentRow, currentCol);
               }

           } 
           else if (currentCol > 0 &&( map[currentRow, currentCol - 1] == '#' || map[currentRow, currentCol - 1] == 'B' ) && (currentCol - 1 != prevCol || currentRow != prevRow))
           {
               if (map[currentRow, currentCol - 1] == 'B')
               {
                   prevRow = currentRow; prevCol = currentCol;
                   answer[p++] = new Position(currentRow, --currentCol);
                   break;
               }
               else
               {
                   prevRow = currentRow; prevCol = currentCol;
                   answer[p++] = new Position(currentRow, --currentCol);
               }
           }
          else if ( currentCol < map.GetLength(1)-1 && (map[currentRow, currentCol + 1] == '#' || map[currentRow, currentCol + 1] == 'B') && (currentCol + 1 != prevCol || currentRow != prevRow))
           {
               if (map[currentRow, currentCol + 1] == 'B')
               {
                   prevRow = currentRow; prevCol = currentCol;
                   answer[p++] = new Position(currentRow, ++currentCol);
                   break;
               }
               else
               {
                   prevRow = currentRow; prevCol = currentCol;
                   answer[p++] = new Position(currentRow, ++currentCol);
               }
           }
          else
          {
              break;
          }
       }
       
       return answer;
    }

    public static Tower[] FindTowers(char[,] map)
    {
        Tower[] towers = new Tower[2];
        for (int i = 0; i < map.GetLength(0); i++)
        {
            
            for (int j = 0; j < map.GetLength(1); j++)
            {
                if (map[i, j] == 'A')
                {
                    towers[0] = new ArrowTower(new Position(i, j));
                }
                else if(map[i, j] == 'C')
                {
                    towers[1] = new CannonTower(new Position(i, j));

                }
            }
        }
        return towers;
    }

    
    
   
    
}