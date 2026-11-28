# Prison mobile

Jeu d’évasion multijoueur en 3D. Les règles ci-dessous servent de point de départ à la conception.

## Aperçu Windows

Ouvre ce dossier dans Unity Hub, puis sélectionne **Prison mobile → Jouer à l’aperçu** dans l’éditeur.
Choisis ton nom et ta tenue, puis déplace-toi avec les flèches ou WASD / ZQSD.
Dans l’aile, rejoins le poste bleu pour travailler et la caisse verte de ta cellule pour déposer ou retirer des jetons.

## La vie en prison

1. À l’admission, le joueur personnalise son avatar et reçoit une place dans une cellule à deux lits maximum.
2. Il commence sans équipement. Il peut gagner des jetons en travaillant ou en trouver pendant ses déplacements. La buanderie et la cuisine sont deux premiers postes possibles.
3. Il utilise ses jetons pour obtenir du matériel. Les bandages rendent des points de vie et d’autres consommables donnent des effets temporaires, comme une récupération d’endurance plus rapide.
4. Il peut combattre d’autres joueurs avec des armes du jeu. Le tableau affiche les éliminations, les dégâts infligés et les dégâts reçus pendant la vie en cours. À sa mort, ses trois compteurs reviennent à zéro. Son adversaire conserve le crédit de l’élimination jusqu’à sa propre mort.
5. À la mort, tous les jetons portés vont au joueur qui a porté le coup fatal et les objets portés sont perdus. La victime repart avec son score à zéro. Elle peut déposer et retirer des jetons et des objets dans les cachettes de sa cellule. Ce qui est caché reste sur place après la mort. L'accès du codétenu aux cachettes reste à décider.
6. L'évasion demande plusieurs réussites. Le premier parcours devra relier les activités du quotidien, la préparation et une dernière étape en équipe ou en solo, selon la règle retenue.

## Première version à construire

Premier essai sur PC Windows, au clavier et à la souris. Deux connexions, un écran de création d'avatar, une aile de prison, des cellules et un premier travail rémunéré. La même partie devra ensuite permettre les dépôts et retraits en cellule, les soins, un combat, une réapparition et un premier parcours d'évasion.

Le projet contient aussi les règles des cellules, du score par vie, du butin et du stockage. L’aperçu est local. La connexion multijoueur, les combats et l’évasion restent à intégrer à la scène.
