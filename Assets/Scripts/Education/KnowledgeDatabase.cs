using System.Collections.Generic;
[System.Serializable] public class KnowledgeEntry{public string title,period,description;public KnowledgeEntry(string a,string b,string c){title=a;period=b;description=c;}}
public static class KnowledgeDatabase{
 public static readonly List<KnowledgeEntry> Entries=new List<KnowledgeEntry>{
 new KnowledgeEntry("Karnak Temple","Mainly New Kingdom and later","A major temple complex at Thebes expanded by many rulers."),
 new KnowledgeEntry("Valley of the Kings","New Kingdom","A royal burial area on the west bank of ancient Thebes."),
 new KnowledgeEntry("Ankh","Ancient Egyptian symbol","A hieroglyphic sign associated with life, not a simple alphabet letter."),
 new KnowledgeEntry("Abydos","Middle and New Kingdom especially","An important religious centre associated with Osiris.")};}
