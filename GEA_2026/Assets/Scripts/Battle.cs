using UnityEngine;

public class Battle : MonoBehaviour
{
    public int heroHp = 100;
    public int heroAttack = 30;
    public int heroDefense = 10;

    public int monsterHp = 80;
    public int monsterAttack = 25;
    public int monsterDefense = 5;

    void Attack(int turn, Fighter attacker, Fighter target)
    {
        int damage = attacker.GetDamageTo(target);

        target.TakeDamage(damage);

        Debug.Log(turn + " 턴: " + attacker.name + "의 공격 " + damage + ", " + target.name + " 체력 " + target.hp);
    }

    [ContextMenu("전투")]
    void StartBattle()
    {
        Fighter hero = new Fighter("용사", heroHp, heroAttack, heroDefense);

        Fighter monster = new Fighter("슬라임", monsterHp, monsterAttack, monsterDefense);

        int turn = 1;

        while (!hero.IsDead() && !monster.IsDead())
        {
            Attack(turn, hero, monster);

            if (!monster.IsDead())
            {
                Attack(turn, monster, hero);
            }

            turn++;
        }

        if (monster.IsDead())
        {
            Debug.Log("용사 승리 (" + (turn - 1) + " 턴)");
        }
        else
        {
            Debug.Log("슬라임 승리 (" + (turn - 1) + " 턴)");
        }
    }
}
