using System.Collections.Generic;
using UnityEngine;

// 일반 무기
struct NormalWeapon
{
    public string name;
    public int power;
}



// 전설 무기
class LegendaryWeapon
{
    public string name;
    public int power;
}




// 몬스터 기본 능력치
struct BaseStats
{
    public int hp;
    public int atk;
}




// 몬스터 스킬
class SkillSet
{
    public string skillName;
    public float multiplier;
}




// 몬스터 템플릿
class MonsterTemplate
{
    public string name;
    public BaseStats stats;
    public List<SkillSet> skills = new List<SkillSet>();

    public MonsterTemplate Clone()
    {
        MonsterTemplate copy = new MonsterTemplate();

        copy.name = name;
        copy.stats = stats;

        
        foreach (SkillSet skill in skills)
        {

            SkillSet newSkill = new SkillSet();
            newSkill.skillName = skill.skillName;
            newSkill.multiplier = skill.multiplier;


            copy.skills.Add(newSkill);


        }


        return copy;



    }


}




// 무기랑 몬스터 복사
public class WeaponCopyDemo : MonoBehaviour
{
    LegendaryWeapon original;
    LegendaryWeapon linked;



    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q)) TestNormalWeapon();
        if (Input.GetKeyDown(KeyCode.W)) TestLegendaryWeapon();
        if (Input.GetKeyDown(KeyCode.E)) ClearLegendaryLink();
        if (Input.GetKeyDown(KeyCode.R)) TestMonsterClone();
    }





    void TestNormalWeapon()
    {
        NormalWeapon originalWeapon = new NormalWeapon();
        originalWeapon.name = "일반 검";
        originalWeapon.power = 10;



        NormalWeapon copy = originalWeapon;
        copy.power = 50;



        Debug.Log("[Q] " + originalWeapon.name + " 원본 공격력: " + originalWeapon.power + " / 복사본 공격력: " + copy.power);

    }

    void TestLegendaryWeapon()
    {
        original = new LegendaryWeapon();
        original.name = "전설 검";
        original.power = 100;

        linked = original;
        linked.power = 999;

        Debug.Log("[W] " + original.name + " 원본 공격력: " + original.power
            + " / 연결된 무기 공격력: " + linked.power);
    }



    void ClearLegendaryLink()
    {
        if (original == null)
        {
            Debug.Log("[E] W를 눌러 전설 무기를 먼저 생성하세요.");
            return;
        }



        linked = null;

        Debug.Log("[E] linked가 null인지 확인 : " + (linked == null));
        Debug.Log("[E] original로 접근 가능. 공격력: " + original.power);
    }





    void TestMonsterClone()
    {


        MonsterTemplate template = new MonsterTemplate();
        template.name = "드래곤";
        template.stats.hp = 1000;
        template.stats.atk = 100;




        SkillSet fire = new SkillSet();
        fire.skillName = "화염방사";
        fire.multiplier = 1.5f;
        template.skills.Add(fire);




        MonsterTemplate instance = template.Clone();
        instance.name = "드래곤_인스턴스1";
        instance.stats.hp = 500;
        instance.skills[0].multiplier = 9.9f;




        Debug.Log("[R] " + template.name + " HP: " + template.stats.hp + " / " + template.skills[0].skillName + ": " + template.skills[0].multiplier + "배");
        Debug.Log("[R] " + instance.name + " HP: " + instance.stats.hp + " / " + instance.skills[0].skillName + ": " + instance.skills[0].multiplier + "배");

    }



}