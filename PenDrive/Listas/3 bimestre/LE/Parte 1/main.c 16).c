#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[]) {
	int n[4][4], cont1, cont2, maior, r[4];
	
	for(cont1=0; cont1 < 4; cont1++){
		for (cont2=0;cont2<4;cont2++){
			printf("Digite valores\n");
			scanf("%i",&n[cont1][cont2]);
		}
	}
	
		
	for(cont1=0; cont1 < 4; cont1++){
		for (cont2=0;cont2<4;cont2++){
	    	if (maior < n[cont1][cont2]){
	    		maior = n[cont1][cont2];
			}
		}
	}
	
	for(cont1=0; cont1 < 4; cont1++){
		for (cont2=0; cont2 < 4; cont2++){
			if (maior == n[cont1][cont2]){
	    		printf("Maior linha %i coluna %i =  %i\n", cont1, cont2, n[cont1][cont2]);
	    	}
		}
	}
  system("PAUSE");	
	return 0;
}

