using System;
class JaguArr{
	static void Main(){
		int [][][]arr=new int[2][][];
		arr[0]=new int[3][];
		arr[1]=new int[2][];
		
		arr[0][0]=new int[3];
		arr[0][1]=new int[1];
		arr[0][2]=new int[2];
		
		arr[1][0]=new int[3];
		arr[1][1]=new int[2];
		
		
		Console.WriteLine(arr.Length);
		Console.WriteLine(arr.GetLength(0));
		Console.WriteLine(arr[0].Length);
		Console.WriteLine(arr[1].Length);
		Console.WriteLine(arr[0][0].Length);
		Console.WriteLine(arr[0][1].Length);
		Console.WriteLine(arr[0][2].Length);
		Console.WriteLine(arr[1][0].Length);
		Console.WriteLine(arr[1][1].Length);
		
		for(int i=0;i<arr.Length;i++){
			for(int j=0;j<arr[i].Length;j++){
				for(int k=0;k<arr[i][j].Length;k++){
				arr[i][j][k]=Convert.ToInt32(Console.ReadLine());
				Console.WriteLine("arr[{0}][{1}][{2}]:{3}",i,j,k,arr[i][j][k]);
				}
			}
		}
	}
}