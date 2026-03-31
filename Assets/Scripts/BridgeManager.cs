using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeManager : MonoBehaviour
{
    public Transform leftSide, rightSide;
    // reference ke parent bridgenya
    // kenapa yang diambil tu parentnya? karna biar bisa discale langsung dan memanjang
    public Transform leftSideParent, rightSideParent, goalTransform;

    public GameObject glassPrefab;

    public int totalRow;
    public float glassOffset;
    public float bridgeLengthMultiplier;

    public Glass[,] glasses;

    public static BridgeManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        SpawnGlass();
    }

    private void SpawnGlass()
    {
        // sesuai dengan berapa banyak kacanya dan ada 2 kolom doang
        glasses = new Glass[totalRow, 2];

        // panjangnya menyesuaikan dengan banyaknya rownya
        bridgeLengthMultiplier *= totalRow;

        // ubah panjang alias scale dari parent nya
        // x dan y nya tetep, yang memanjang cuma z nya doang
        leftSideParent.localScale = new Vector3(leftSideParent.localScale.x, leftSideParent.localScale.y, bridgeLengthMultiplier);
        rightSideParent.localScale = leftSideParent.localScale;

        // ubah posisi goalnya juga, yang berubah cuma z nya doang
        // nambahnya dari row paling akhir
        goalTransform.position = new Vector3(0, 0, (float)totalRow * 2.12f + glassOffset);

        for (int i = 0; i < totalRow; i++)
        {
            // spawn kacanya sejumlah rownya
            GameObject left = Instantiate(glassPrefab, leftSide);
            GameObject right = Instantiate(glassPrefab, rightSide);

            // kenapa dikali 2? biar ada jaraknya untuk setiap glassnya. kalau nggak ada angkanya alias 1
            // maka nggak ada jaraknya
            // kenapa ditambah glassoffset? biar ada jarak dari starting point nya.
            left.transform.localPosition = new Vector3(0, 0, i * 2 + glassOffset);
            right.transform.localPosition = new Vector3(0, 0, i * 2 + glassOffset);

            Glass glassLeft = left.GetComponent<Glass>();
            Glass glassRight = right.GetComponent<Glass>();

            glasses[i, 0] = glassLeft; // 0 itu = kiri
            glasses[i, 1] = glassRight; // 1 itu yang kanan

            // cek apakah right glassnya broken
            bool isRightGlassBroken = RightIsTheBrokenGlass();
            if (isRightGlassBroken) glassRight.isBrokenGlass = true;
            else glassLeft.isBrokenGlass = true;
        }
    }

    // fungsi buat ngebikin right side jadi broken glassnya
    private bool RightIsTheBrokenGlass()
    {
        // awalnya gak rusak
        bool rightBroken = false;

        int randomSide = Random.Range(0, 2); // dapat 0 atau 1, 2 exclusive

        if (randomSide == 0) // kalau dapat yang kanan
        {
            // maka yangkanan rusak
            rightBroken = true;
        }
        else rightBroken = false; // gak rusak

        // balikin apakah yg kanan rusak apa kaga?
        return rightBroken;
    }
}
