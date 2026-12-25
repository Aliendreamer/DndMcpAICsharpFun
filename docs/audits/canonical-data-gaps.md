# Canonical data gaps

Written by `Tools/GapAudit`; run it again instead of editing this file. Nothing was filled: filling a gap is a later decision, per field.

- Left out of our book files: `dragonborn-slice`, `system-reference-document`. Declined entities are not compared.
- Feature use counts and prose are not compared.
- **same**: we hold this value. **added**: the source holds it and we do not. **differs**: we hold another value; which side is right was not checked.
- **elsewhere**: we hold it in a list of the book file. **removed**: a review set our field to nothing.

## Licences

| source | licence |
| --- | --- |
| Foundry dnd5e | content CC-BY-4.0, credit required; code MIT |

## Foundry dnd5e

Licence: content CC-BY-4.0, credit required; code MIT.

### Foundry dnd5e: matching

A matched entry counts under our type, the others under the source's.

| type | matched | unmatched | ambiguous |
| --- | --- | --- | --- |
| Class | 24 | 0 | 0 |
| Subclass | 12 | 0 | 0 |
| Race | 14 | 4 | 0 |
| Background | 5 | 0 | 0 |
| Feat | 17 | 0 | 0 |
| Spell | 621 | 37 | 0 |
| Weapon | 73 | 3 | 0 |
| Armor | 19 | 7 | 0 |
| Item | 218 | 161 | 2 |
| MagicItem | 444 | 480 | 0 |
| Monster | 570 | 55 | 81 |

### Foundry dnd5e: fields

| type | field | same | added | differs | elsewhere | removed | samples added | samples differing |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MagicItem | value | 0 | 419 | 0 | 0 | 0 | Adamantine Armor [2024] = 40000; Alchemy Jug = 40000; Amulet of Health = 400000 | - |
| MagicItem | charges | 0 | 146 | 0 | 0 | 0 | Armor of Invulnerability [2024] = 1; Bag of Beans [2024] = 12; Boots of Speed = 1 | - |
| MagicItem | recharge | 0 | 104 | 0 | 0 | 0 | Armor of Invulnerability [2024] = dawn; Boots of Speed = restLong; Boots of Speed [2024] = restLong | - |
| MagicItem | weight | 191 | 3 | 67 | 0 | 0 | Ammunition of Slaying [2024] = 0.02; Carpet of Flying [2024] = 5; Dwarven Plate [2024] = 65 | Amulet of Health: ours 1, theirs 0.1; Amulet of Proof Against Detection and Location: ours 1, theirs 0.1; Amulet of the Planes: ours 1, theirs 0.1 |
| Monster | hp | 564 | 1 | 4 | 0 | 0 | Avatar of Death = 1 | Balor [2024]: ours 300 (24d12 + 144), theirs 287 (23d12 + 138); Draconic Spirit [2024]: ours (long), theirs 50 (50); Giant Insect [2024]: ours (long), theirs 30 (30) |
| Monster | cr | 564 | 1 | 0 | 0 | 0 | Giant Fly = 0 | - |
| Item | weight | 162 | 0 | 7 | 0 | 0 | - | Bagpipes [2024]: ours 6, theirs 1; Herbalism Kit [2024]: ours 3, theirs 8; Waterskin [2024]: ours 5, theirs 1 |
| MagicItem | rarity | 427 | 0 | 6 | 0 | 0 | - | Crystal Ball: ours varies, theirs very rare; Mirror of Life Trapping: ours very rare, theirs uncommon; Periapt of Wound Closure: ours uncommon, theirs rare |
| Monster | ac | 427 | 0 | 6 | 0 | 0 | - | Azer: ours \[17\], theirs \[15\]; Draconic Spirit [2024]: ours (long), theirs \[14\]; Dryad: ours \[11\], theirs \[16\] |
| Spell | school | 618 | 0 | 3 | 0 | 0 | - | Mass Cure Wounds: ours C, theirs V; Mass Heal: ours C, theirs V; Revivify: ours C, theirs N |
| Monster | cha | 569 | 0 | 1 | 0 | 0 | - | Ancient White Dragon [2024]: ours 14, theirs 18 |
| Class | hd | 24 | 0 | 0 | 0 | 0 | - | - |
| Spell | level | 621 | 0 | 0 | 0 | 0 | - | - |
| Weapon | value | 72 | 0 | 0 | 0 | 0 | - | - |
| Weapon | weight | 70 | 0 | 0 | 0 | 0 | - | - |
| Armor | value | 19 | 0 | 0 | 0 | 0 | - | - |
| Armor | weight | 19 | 0 | 0 | 0 | 0 | - | - |
| Item | value | 214 | 0 | 0 | 0 | 0 | - | - |
| MagicItem | reqAttune | 242 | 0 | 0 | 0 | 0 | - | - |
| Monster | con | 570 | 0 | 0 | 0 | 0 | - | - |
| Monster | dex | 570 | 0 | 0 | 0 | 0 | - | - |
| Monster | int | 570 | 0 | 0 | 0 | 0 | - | - |
| Monster | str | 570 | 0 | 0 | 0 | 0 | - | - |
| Monster | wis | 570 | 0 | 0 | 0 | 0 | - | - |

### Foundry dnd5e: read, not compared

Keys of the source that have no field of ours here, with the number of entries that hold them.

| type | keys (entries) |
| --- | --- |
| Class | advancement (24), identifier (24), levels (24), primaryAbility (24), spellcasting (24), startingEquipment (24), wealth (24), hitDiceUsed (12), properties (12) |
| Subclass | advancement (12), classIdentifier (12), identifier (12), spellcasting (12) |
| Race | advancement (18), identifier (18), movement (18), senses (18), type (18) |
| Background | advancement (5), identifier (5), startingEquipment (5), wealth (4) |
| Feat | activities (17), enchant (17), identifier (17), prerequisites (17), properties (17), requirements (17), type (17), uses (17), advancement (11), cover (2), crewed (2) |
| Spell | activation (658), activities (658), duration (658), identifier (658), materials (658), properties (658), range (658), target (658), uses (658), preparation (586), method (72), prepared (72) |
| Weapon | activities (76), ammunition (76), armor (76), attuned (76), container (76), cover (76), crewed (76), damage (76), equipped (76), hp (76), identified (76), identifier (76), magicalBonus (76), proficient (76), properties (76), quantity (76), range (76), type (76), unidentified (76), mastery (53) |
| Armor | activities (26), armor (26), attuned (26), container (26), cover (26), crewed (26), equipped (26), hp (26), identified (26), identifier (26), proficient (26), properties (26), quantity (26), speed (26), strength (26), type (26), unidentified (26) |
| Item | container (381), identified (381), identifier (381), properties (381), quantity (381), unidentified (381), type (321), attuned (290), equipped (290), activities (230), proficient (131), damage (110), magicalBonus (110), ability (73), bonus (73), chatFlavor (73), capacity (60), currency (60), armor (58), cover (58), crewed (58), hp (58), strength (47), speed (36), weight of an equipment pack without its contents (14), ammunition (11), range (11), mastery (6), rarities (2) |
| MagicItem | container (924), identified (924), identifier (924), properties (924), quantity (924), unidentified (924), attuned (923), equipped (923), type (916), activities (915), armor (700), cover (688), crewed (688), hp (688), proficient (688), damage (522), magicalBonus (522), strength (388), ammunition (300), range (300), speed (187), mastery (163), capacity (13), currency (13), rarities (3) |
| Monster | attributes.attunement (706), attributes.concentration (706), attributes.death (706), attributes.exhaustion (706), attributes.hd (706), attributes.init (706), attributes.movement (706), attributes.senses (706), attributes.spellcasting (706), bonuses (706), currency (706), details.alignment (706), details.biography (706), details.bond (706), details.flaw (706), details.ideal (706), details.race (706), details.type (706), resources (706), skills (706), spells (706), tools (706), traits.ci (706), traits.di (706), traits.dm (706), traits.dr (706), traits.dv (706), traits.languages (706), traits.size (706), identifier (664), attributes.loyalty (382), attributes.price (382), attributes.spell (382), details.habitat (382), details.treasure (382), traits.important (382), details.environment (324), details.spellLevel (324), rolls (6) |

Left unread:

- copy of an item inside a container: 113
- document of another kind in a read folder: 391
- entry without a CC-BY-4.0 licence: 35

### Foundry dnd5e: unmatched

We have no entity of this name, type and edition.

- **Race** (4): High Elf; Hill Dwarf; Lightfoot Halfling; Rock Gnome
- **Spell** (17): Acid Arrow; Arcane Hand; Arcane Sword; Arcanist's Magic Aura; Black Tentacles; Faithful Hound; Floating Disk; Freezing Sphere; Hideous Laughter; Instant Summons; Irresistible Dance; Magnificent Mansion; Private Sanctum; Resilient Sphere; Secret Chest; Telepathic Bond; Tiny Hut
- **Spell [2024]** (20): Acid Arrow; Arcane Hand; Arcane Sword; Arcanist's Magic Aura; Black Tentacles; Faithful Hound; Floating Disk; Freezing Sphere; Hideous Laughter; Instant Summons; Irresistible Dance; Locate Object; Magnificent Mansion; Private Sanctum; Resilient Sphere; Secret Chest; Sorcerous Burst; Sunbeam; Telepathic Bond; Tiny Hut
- **Weapon** (3): Hand Crossbow; Heavy Crossbow; Light Crossbow
- **Armor** (7): Half Plate Armor; Hide Armor; Leather Armor; Padded Armor; Plate Armor; Splint Armor; Studded Leather Armor
- **Item** (85): Alchemist's Fire; Alms Box; Antitoxin; Arrow; Bag of Sand; Ball Bearings; Basic Poison; Block of Incense; Blowgun Needle; Book of Lore; Bullseye Lantern; Caltrops; Canvas; Censer; Chalk; Chess Set; Chicken; Cinnamon; Cloves; Common Clothes; Copper; Costume Clothes; Cotton; Cow; Crossbow Bolt; Crossbow Bolt Case; Exotic Saddle; Feed; Fine Clothes; Flask; Flask of Holy Water; Flour; Ginger; Glass Bottle; Goat; Gold; Hempen Rope (50 ft.); Hooded Lantern; Ink Bottle; Iron; Iron Pot; Iron Spike; Jug; Linen; Map Case; Map or Scroll Case; Merchant's Scale; Military Saddle; Miner's Pick; Ox; Pack Saddle; Paper; Parchment; Pepper; Perfume; Pig; Pitcher; Platinum; Playing Cards Set; Pole; Portable Ram; Prayer Book; Prayer Wheel; Rations; Riding Saddle; Saffron; Salt; Scroll Case; Sheep; Silk; Silk Rope (50 ft.); Silver; Sledgehammer; Sling Bullet; Small Knife; Steel Mirror; Stick of Incense; String, 10 ft.; Tankard; Traveler's Clothes; Trinket; Truth Serum; Two-Person Tent; Vestments; Wheat
- **Item [2024]** (74): Activate Folding Boat; Arrows; Assassin's Blood; Balance; Bolts; Bottle, Glass; Bullets, Firearm; Bullets, Sling; Burnt Othur Fumes; Case, Crossbow Bolt; Case, Map or Scroll; Clothes, Fine; Clothes, Traveler's; Collapsing Roof; Comet; Crawler Mucus; Dice; Donjon; Dragonchess; Essence of Ether; Euryale; Falling Net; Fates; Feather Token; Fire-Casting Statue; Flames; Fool; Gem; Handy Haversack; Hidden Pit; Jester; Key; Knight; Lantern, Bullseye; Lantern, Hooded; Malice; Midnight Tears; Moon; Needles; Oil of Taggit; Pale Tincture; Poison, Basic; Poisoned Darts; Poisoned Needle; Pot, Iron; Potion of Healing; Purple Worm Poison; Puzzle; Ram, Portable; Ring; Rogue; Rolling Stone; Ruin; Sage; Scroll; Serpent Venom; Skull; Spell Scroll, Cantrip; Spell Scroll, Level 1; Spider's Sting; Spiked Pit; Spikes, Iron; Star; Sun; Talons; Three-dragon ante; Throne; Torpor; Truth Serum; Void; Water (Pint); Water, fresh (Pint); Water, salt (Pint); Wyvern Poison
- **MagicItem** (401): Adamantine Breastplate; Adamantine Chain Mail; Adamantine Chain Shirt; Adamantine Half Plate Armor; Adamantine Plate Armor; Adamantine Ring Mail; Adamantine Scale Mail; Adamantine Splint Armor; Apparatus of the Crab; Arrow +1; Arrow +2; Arrow +3; Bag of Tricks (Grey); Bag of Tricks (Rust); Bag of Tricks (Tan); Battleaxe +1; Battleaxe +2; Battleaxe +3; Belt of Cloud Giant Strength; Belt of Fire Giant Strength; Belt of Frost Giant Strength; Belt of Hill Giant Strength; Belt of Stone Giant Strength; Belt of Storm Giant Strength; Berserker Battleaxe; Berserker Greataxe; Berserker Handaxe; Blowgun +1; Blowgun +2; Blowgun +3; Bolt of Slaying; Book of Shadows; Brass Horn of Valhalla; Breastplate +1; Breastplate +2; Breastplate +3; Breastplate Armor of Resistance; Bronze Horn of Valhalla; Carpet of Flying (3x5); Carpet of Flying (4x6); Carpet of Flying (5x7); Carpet of Flying (6x9); Chain Mail +1; Chain Mail +2; Chain Mail +3; Chain Mail Armor of Resistance; Chain Shirt +1; Chain Shirt +2; Chain Shirt +3; Chain Shirt Armor of Resistance; Club +1; Club +2; Club +3; Crossbow Bolt +1; Crossbow Bolt +2; Crossbow Bolt +3; Crystal Ball of Mind Reading; Crystal Ball of Telepathy; Crystal Ball of True Seeing; Dagger +1; Dagger +2; Dagger +3; Dancing Greatsword; Dancing Longsword; Dancing Rapier; Dancing Scimitar; Dancing Shortsword; Dart +1; Dart +2; Dart +3; Defender Greatsword; Defender Longsword; Defender Rapier; Defender Scimitar; Defender Shortsword; Dragon Slayer Greatsword; Dragon Slayer Longsword; Dragon Slayer Rapier; Dragon Slayer Scimitar; Dragon Slayer Shortsword; Efficient Quiver; Elemental Gem of Air; Elemental Gem of Earth; Elemental Gem of Fire; Elemental Gem of Water; Feather Token Anchor; Feather Token Bird; Feather Token Fan; Feather Token Swan Boat; Feather Token Tree; Feather Token Whip; Figurine of Wondrous Power (Bronze Griffon); Figurine of Wondrous Power (Ebony Fly); Figurine of Wondrous Power (Golden Lions); Figurine of Wondrous Power (Ivory Goat of Terror); Figurine of Wondrous Power (Ivory Goat of Travail); Figurine of Wondrous Power (Ivory Goat of Traveling); Figurine of Wondrous Power (Marble Elephant); Figurine of Wondrous Power (Obsidian Steed); Figurine of Wondrous Power (Onyx Dog); Figurine of Wondrous Power (Serpentine Owl); Figurine of Wondrous Power (Silver Raven); Flail +1; Flail +2; Flail +3; Flame Tongue Greatsword; Flame Tongue Longsword; Flame Tongue Rapier; Flame Tongue Scimitar; Flame Tongue Shortsword; Frost Brand Greatsword; Frost Brand Longsword; Frost Brand Rapier; Frost Brand Scimitar; Frost Brand Shortsword; Giant Slayer Battleaxe; Giant Slayer Greataxe; Giant Slayer Greatsword; Giant Slayer Handaxe; Giant Slayer Longsword; Giant Slayer Rapier; Giant Slayer Scimitar; Giant Slayer Shortsword; Glaive +1; Glaive +2; Glaive +3; Greataxe +1; Greataxe +2; Greataxe +3; Greatclub +1; Greatclub +2; Greatclub +3; Greatsword +1; Greatsword +2; Greatsword +3; Greatsword of Life Stealing; Greatsword of Sharpness; Greatsword of Wounding; Halberd +1; Halberd +2; Halberd +3; Half Plate Armor +1; Half Plate Armor +2; Half Plate Armor +3; Half Plate Armor of Resistance; Hand Crossbow +1; Hand Crossbow +2; Hand Crossbow +3; Handaxe +1; Handaxe +2; Handaxe +3; Handy Haversack; Heavy Crossbow +1; Heavy Crossbow +2; Heavy Crossbow +3; Hide Armor +1; Hide Armor +2; Hide Armor +3; Hide Armor of Resistance; Holy Avenger Greatsword; Holy Avenger Longsword; Holy Avenger Rapier; Holy Avenger Scimitar; Holy Avenger Shortsword; Instant Fortress; Ioun Stone of Absorption; Ioun Stone of Agility; Ioun Stone of Awareness; Ioun Stone of Fortitude; Ioun Stone of Greater Absorption; Ioun Stone of Insight; Ioun Stone of Intellect; Ioun Stone of Leadership; Ioun Stone of Mastery; Ioun Stone of Protection; Ioun Stone of Regeneration; Ioun Stone of Reserve; Ioun Stone of Strength; Ioun Stone of Sustenance; Iron Bands of Binding; Iron Horn of Valhalla; Javelin +1; Javelin +2; Javelin +3; Lance +1; Lance +2; Lance +3; Leather Armor +1; Leather Armor +2; Leather Armor +3; Leather Armor of Resistance; Light Crossbow +1; Light Crossbow +2; Light Crossbow +3; Light Hammer +1; Light Hammer +2; Light Hammer +3; Longbow +1; Longbow +2; Longbow +3; Longsword +1; Longsword +2; Longsword +3; Longsword of Life Stealing; Longsword of Sharpness; Longsword of Wounding; Luck Blade Greatsword; Luck Blade Longsword; Luck Blade Rapier; Luck Blade Scimitar; Luck Blade Shortsword; Mace +1; Mace +2; Mace +3; Marvelous Pigments; Maul +1; Maul +2; Maul +3; Mithral Breastplate; Mithral Chain Mail; Mithral Chain Shirt; Mithral Half Plate Armor; Mithral Plate Armor; Mithral Ring Mail; Mithral Scale Mail; Mithral Splint Armor; Morningstar +1; Morningstar +2; Morningstar +3; Net +1; Net +2; Net +3; Nine Lives Stealer Greatsword; Nine Lives Stealer Longsword; Nine Lives Stealer Rapier; Nine Lives Stealer Scimitar; Nine Lives Stealer Shortsword; Padded Armor +1; Padded Armor +2; Padded Armor +3; Padded Armor of Resistance; Pike +1; Pike +2; Pike +3; Plate Armor +1; Plate Armor +2; Plate Armor +3; Plate Armor of Resistance; Potion of Acid Resistance; Potion of Cloud Giant Strength; Potion of Cold Resistance; Potion of Fire Giant Strength; Potion of Fire Resistance; Potion of Force Resistance; Potion of Frost Giant Strength; Potion of Greater Healing; Potion of Hill Giant Strength; Potion of Lightning Resistance; Potion of Necrotic Resistance; Potion of Poison Resistance; Potion of Psychic Resistance; Potion of Radiant Resistance; Potion of Stone Giant Strength; Potion of Storm Giant Strength; Potion of Superior Healing; Potion of Supreme Healing; Potion of Thunder Resistance; Quarterstaff +1; Quarterstaff +2; Quarterstaff +3; Rapier +1; Rapier +2; Rapier +3; Rapier of Life Stealing; Rapier of Wounding; Restorative Ointment; Ring Mail +1; Ring Mail +2; Ring Mail +3; Ring Mail Armor of Resistance; Ring of Acid Resistance; Ring of Air Elemental Command; Ring of Cold Resistance; Ring of Earth Elemental Command; Ring of Fire Elemental Command; Ring of Fire Resistance; Ring of Force Resistance; Ring of Lightning Resistance; Ring of Necrotic Resistance; Ring of Poison Resistance; Ring of Psychic Resistance; Ring of Radiant Resistance; Ring of Thunder Resistance; Ring of Water Elemental Command; Scale Mail +1; Scale Mail +2; Scale Mail +3; Scale Mail Armor of Resistance; Scimitar +1; Scimitar +2; Scimitar +3; Scimitar of Life Stealing; Scimitar of Sharpness; Scimitar of Wounding; Shield +1; Shield +2; Shield +3; Shortbow +1; Shortbow +2; Shortbow +3; Shortsword +1; Shortsword +2; Shortsword +3; Shortsword of Life Stealing; Shortsword of Wounding; Sickle +1; Sickle +2; Sickle +3; Silver Horn of Valhalla; Sling +1; Sling +2; Sling +3; Sling Bullet +1; Sling Bullet +2; Sling Bullet +3; Sling Bullet of Slaying; Spear +1; Spear +2; Spear +3; Spell Scroll 1st Level; Spell Scroll 2nd Level; Spell Scroll 3rd Level; Spell Scroll 4th Level; Spell Scroll 5th Level; Spell Scroll 6th Level; Spell Scroll 7th Level; Spell Scroll 8th Level; Spell Scroll 9th Level; Spell Scroll Cantrip; Splint Armor +1; Splint Armor +2; Splint Armor +3; Splint Armor of Resistance; Studded Leather Armor +1; Studded Leather Armor +2; Studded Leather Armor +3; Studded Leather Armor of Resistance; Trident +1; Trident +2; Trident +3; Vicious Battleaxe; Vicious Blowgun; Vicious Club; Vicious Dagger; Vicious Dart; Vicious Flail; Vicious Glaive; Vicious Greataxe; Vicious Greatclub; Vicious Greatsword; Vicious Halberd; Vicious Hand Crossbow; Vicious Handaxe; Vicious Heavy Crossbow; Vicious Javelin; Vicious Lance; Vicious Light Crossbow; Vicious Light Hammer; Vicious Longbow; Vicious Longsword; Vicious Mace; Vicious Maul; Vicious Morningstar; Vicious Pike; Vicious Quarterstaff; Vicious Rapier; Vicious Scimitar; Vicious Shortbow; Vicious Shortsword; Vicious Sickle; Vicious Sling; Vicious Spear; Vicious Trident; Vicious War Pick; Vicious Warhammer; Vicious Whip; Vorpal Greatsword; Vorpal Longsword; Vorpal Scimitar; Wand of the War Mage +1; Wand of the War Mage +2; Wand of the War Mage +3; War Pick +1; War Pick +2; War Pick +3; Warhammer +1; Warhammer +2; Warhammer +3; Whip +1; Whip +2; Whip +3
- **MagicItem [2024]** (79): Air Ring of Elemental Command; Apparatus of the Crab; Belt of Giant Strength (cloud); Belt of Giant Strength (fire); Belt of Giant Strength (frost); Belt of Giant Strength (hill); Belt of Giant Strength (stone); Belt of Giant Strength (storm); Brass Horn of Valhalla; Bronze Griffon; Bronze Horn of Valhalla; Clawed Gauntlet; Dancing Sword; Dragon Orb; Earth Ring of Elemental Command; Ebony Fly; Efficient Quiver; Elemental Gem (Blue Sapphire); Elemental Gem (Emerald); Elemental Gem (Red Corundum); Elemental Gem (Yellow Diamond); Feather Token (Anchor); Feather Token (Bird); Feather Token (Fan); Feather Token (Swan Boat); Feather Token (Tree); Feather Token (Whip); Fire Ring of Elemental Command; Golden Lions; Gray Bag of Tricks; Instant Fortress; Ioun Stone of Absorption; Ioun Stone of Agility; Ioun Stone of Awareness; Ioun Stone of Fortitude; Ioun Stone of Greater Absorption; Ioun Stone of Insight; Ioun Stone of Intellect; Ioun Stone of Leadership; Ioun Stone of Mastery; Ioun Stone of Protection; Ioun Stone of Regeneration; Ioun Stone of Reserve; Ioun Stone of Strength; Ioun Stone of Sustenance; Iron Bands; Iron Horn of Valhalla; Ivory Goats; Marble Elephant; Marvelous Pigments; Mysterious Deck; Obsidian Steed; Onyx Dog; Potion of Giant Strength (Cloud); Potion of Giant Strength (Fire); Potion of Giant Strength (Frost); Potion of Giant Strength (Hill); Potion of Giant Strength (Stone); Potion of Giant Strength (Storm); Potion of Healing; Potion of Healing (Greater); Potion of Healing (Superior); Potion of Healing (Supreme); Rust Bag of Tricks; Serpentine Owl; Silver Horn of Valhalla; Silver Raven; Spell Scroll, 1st Level; Spell Scroll, 2nd Level; Spell Scroll, 3rd Level; Spell Scroll, 4th Level; Spell Scroll, 5th Level; Spell Scroll, 6th Level; Spell Scroll, 7th Level; Spell Scroll, 8th Level; Spell Scroll, 9th Level; Spell Scroll, Cantrip; Tan Bag of Tricks; Water Ring of Elemental Command
- **Monster** (13): Deep Gnome; Giant Rat (Diseased); Guardian of Faith; Huge Animated Object; Large Animated Object; Medium Animated Object; Small Animated Object; Spiritual Weapon; Swarm of Beetles; Swarm of Centipedes; Swarm of Spiders; Swarm of Wasps; Tiny Animated Object
- **Monster [2024]** (41): Arcane Eye; Arcane Hand; Arcane Sword; Carpet of Flying (3 by 5 ft.); Carpet of Flying (4 by 6 ft.); Carpet of Flying (5 by 7 ft.); Carpet of Flying (6 by 9 ft.); Celestial Steed; Conjured Air Elemental; Conjured Animals; Conjured Earth Elemental; Conjured Fey; Conjured Fire Elemental; Conjured Water Elemental; Dancing Light (Medium); Dancing Light (Tiny); Dancing Sword; Duplicate; Faithful Hound; Fey Steed; Fiend Steed; Flaming Sphere; Floating Disk; Floating Whip; Goat of Traveling; Guardian of Faith; Huge Animated Object; Illusory Creature; Illusory Object; Illusory Phenomenon; Invisible Sensor; Large Animated Object; Light; Mage Hand; Medium Animated Object; Phantom Steed; Secret Chest; Small Animated Object; Spiritual Weapon; Tiny Animated Object; Unseen Servant

### Foundry dnd5e: ambiguous

We have several and nothing says which.

- **Item** (2): Shawm; Spyglass
- **Monster** (30): Bat; Black Bear; Boar; Brown Bear; Cat; Constrictor Snake; Crocodile; Dire Wolf; Frog; Giant Eagle; Giant Spider; Imp; Lion; Mastiff; Mule; Owl; Panther; Poisonous Snake; Pseudodragon; Quasit; Rat; Raven; Reef Shark; Riding Horse; Skeleton; Sprite; Tiger; Warhorse; Wolf; Zombie
- **Monster [2024]** (51): Ape; Badger; Bat; Black Bear; Boar; Brown Bear; Camel; Cat; Constrictor Snake; Crab; Crocodile; Dire Wolf; Draft Horse; Elephant; Elk; Frog; Giant Badger; Giant Crab; Giant Goat; Giant Seahorse; Giant Spider; Giant Weasel; Goat; Hawk; Imp; Lion; Lizard; Mastiff; Mule; Octopus; Owl; Panther; Pony; Pseudodragon; Quasit; Rat; Raven; Reef Shark; Riding Horse; Scorpion; Skeleton; Sphinx of Wonder; Spider; Sprite; Tiger; Vampire Familiar; Venomous Snake; Warhorse; Weasel; Wolf; Zombie
